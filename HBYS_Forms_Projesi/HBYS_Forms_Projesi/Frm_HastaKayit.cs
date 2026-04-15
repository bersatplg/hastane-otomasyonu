using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_HastaKayit : Form
	{
		private int SeciliHastaID = -1; 

		public Frm_HastaKayit()
		{
			InitializeComponent();
		}

		private void Frm_HastaKayit_Load(object sender, EventArgs e)
		{
			HastaListesiniGetir();
			Ortala(); 
			dgv_Hastalar.DataBindingComplete += dgv_Hastalar_DataBindingComplete;
		}
		private void Frm_HastaKayit_Resize(object sender, EventArgs e)
		{
			Ortala();
		}
		private void Ortala()
		{
			if (this.Controls.ContainsKey("pnl_Orta"))
			{
				Control pnl = this.Controls["pnl_Orta"];
				pnl.Left = (this.ClientSize.Width - pnl.Width) / 2;
				pnl.Top = (this.ClientSize.Height - pnl.Height) / 2;
			}
		}
		private void HastaListesiniGetir(string aramaMetni = "")
		{
			dgv_Hastalar.DataSource = null;
			string query = "SELECT HastaID, TC_Kimlik_No, Ad, Soyad, Telefon, Adres, DogumTarihi, Cinsiyet, KayitTarihi FROM Hasta ORDER BY KayitTarihi DESC";
			dgv_Hastalar.DataSource = DbHelper.GetData(query);

			if (dgv_Hastalar.Columns.Contains("HastaID"))
			{
				dgv_Hastalar.Columns["HastaID"].Visible = false;
			}
		}
		private void dgv_Hastalar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			if (dgv_Hastalar.Rows.Count == 0) return;
			dgv_Hastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

			dgv_Hastalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv_Hastalar.RowHeadersVisible = false; 
			dgv_Hastalar.EnableHeadersVisualStyles = false;

			dgv_Hastalar.RowTemplate.Height = 30; 
			dgv_Hastalar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
			dgv_Hastalar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
			dgv_Hastalar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
			dgv_Hastalar.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Hastalar.ColumnHeadersHeight = 40;
			foreach (DataGridViewColumn col in dgv_Hastalar.Columns)
			{
				col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}
			dgv_Hastalar.Columns["Ad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgv_Hastalar.Columns["Soyad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgv_Hastalar.Columns["Ad"].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0); 
			dgv_Hastalar.Columns["Soyad"].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);

			if (dgv_Hastalar.Columns.Contains("Adres"))
			{
				dgv_Hastalar.Columns["Adres"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_Hastalar.Columns["Adres"].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
			}
			dgv_Hastalar.Columns["TC_Kimlik_No"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["Ad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["Soyad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["Telefon"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["DogumTarihi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["Cinsiyet"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			dgv_Hastalar.Columns["KayitTarihi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

			if (dgv_Hastalar.Columns.Contains("Adres"))
			{
				dgv_Hastalar.Columns["Adres"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv_Hastalar.Columns["Adres"].MinimumWidth = 100;
			}
			dgv_Hastalar.Columns["TC_Kimlik_No"].HeaderText = "T.C. Kimlik No";
			dgv_Hastalar.Columns["Ad"].HeaderText = "Adı";
			dgv_Hastalar.Columns["Soyad"].HeaderText = "Soyadı";
			dgv_Hastalar.Columns["Telefon"].HeaderText = "Telefon";

			if (dgv_Hastalar.Columns.Contains("Adres")) dgv_Hastalar.Columns["Adres"].HeaderText = "Adres";
			dgv_Hastalar.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
			dgv_Hastalar.Columns["Cinsiyet"].HeaderText = "Cinsiyet";
			dgv_Hastalar.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
			}			
		private void AlanlariTemizle()
		{
			txt_TC.Clear();
			txt_Ad.Clear();
			txt_Soyad.Clear();
			txt_Telefon.Clear();
			txt_Adres.Clear();
			rb_Kadin.Checked = false;
			rb_Erkek.Checked = false;
			dtp_DogumTarihi.Value = DateTime.Today;
			SeciliHastaID = -1; 
		}

		private void btn_Kaydet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txt_TC.Text) || string.IsNullOrWhiteSpace(txt_Ad.Text) || string.IsNullOrWhiteSpace(txt_Soyad.Text))
			{
				MessageBox.Show("T.C., Ad ve Soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (txt_TC.Text.Length != 11)
			{
				MessageBox.Show("T.C. Kimlik Numarası 11 haneli olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			string cinsiyetDegeri = "";
			if (rb_Kadin.Checked) { cinsiyetDegeri = "Kadın"; }
			else if (rb_Erkek.Checked) { cinsiyetDegeri = "Erkek"; }
			else
			{
				MessageBox.Show("Cinsiyet seçimi zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string query = @"
                INSERT INTO Hasta (TC_Kimlik_No, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Adres, KayitTarihi) 
                VALUES (@tc, @ad, @soyad, @dogumTarihi, @cinsiyet, @telefon, @adres, @kayitTarihi)";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tc", txt_TC.Text),
				new SqlParameter("@ad", txt_Ad.Text),
				new SqlParameter("@soyad", txt_Soyad.Text),
				new SqlParameter("@dogumTarihi", dtp_DogumTarihi.Value.Date),
				new SqlParameter("@cinsiyet", cinsiyetDegeri),
				new SqlParameter("@telefon", txt_Telefon.Text),
				new SqlParameter("@adres", txt_Adres.Text),
				new SqlParameter("@kayitTarihi", DateTime.Now.Date)
			};

			int result = DbHelper.ExecuteCommand(query, parameters);
			if (result > 0)
			{
				MessageBox.Show("Yeni Hasta Kaydı Başarıyla Eklendi!", "Başarılı");
				HastaListesiniGetir();
				AlanlariTemizle();
			}
			else
			{
				MessageBox.Show("Kayıt Başarısız Oldu. Bağlantı veya Sorguyu Kontrol Edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btn_Guncelle_Click(object objectSender, EventArgs eventArgs)
		{
			if (SeciliHastaID == -1)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz hastayı listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (string.IsNullOrWhiteSpace(txt_TC.Text) || string.IsNullOrWhiteSpace(txt_Ad.Text) || string.IsNullOrWhiteSpace(txt_Soyad.Text))
			{
				MessageBox.Show("T.C., Ad ve Soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string cinsiyetDegeri = "";
			if (rb_Kadin.Checked) { cinsiyetDegeri = "Kadın"; }
			else if (rb_Erkek.Checked) { cinsiyetDegeri = "Erkek"; }
			else { MessageBox.Show("Cinsiyet seçimi zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

			string query = @"
                UPDATE Hasta SET 
                    TC_Kimlik_No = @tc, 
                    Ad = @ad, 
                    Soyad = @soyad, 
                    DogumTarihi = @dogumTarihi, 
                    Cinsiyet = @cinsiyet, 
                    Telefon = @telefon, 
                    Adres = @adres 
                WHERE HastaID = @id";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tc", txt_TC.Text),
				new SqlParameter("@ad", txt_Ad.Text),
				new SqlParameter("@soyad", txt_Soyad.Text),
				new SqlParameter("@dogumTarihi", dtp_DogumTarihi.Value.Date),
				new SqlParameter("@cinsiyet", cinsiyetDegeri),
				new SqlParameter("@telefon", txt_Telefon.Text),
				new SqlParameter("@adres", txt_Adres.Text),
				new SqlParameter("@id", SeciliHastaID)
			};

			int result = DbHelper.ExecuteCommand(query, parameters);

			if (result > 0)
			{
				MessageBox.Show("Hasta Bilgileri Başarıyla Güncellendi!", "Başarılı");
				HastaListesiniGetir();
				AlanlariTemizle();
			}
			else
			{
				MessageBox.Show("Güncelleme işlemi başarısız oldu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btn_Sil_Click(object objectSender, EventArgs eventArgs)
		{

			if (SeciliHastaID == -1)
			{
				MessageBox.Show("Lütfen silmek istediğiniz hastayı listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult sonuc = MessageBox.Show("Seçili hasta kaydını silmek istediğinizden emin misiniz? Bu işlem geri alınamaz!", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (sonuc == DialogResult.Yes)
			{

				string query = "DELETE FROM Hasta WHERE HastaID = @id";

				SqlParameter[] parameters = new SqlParameter[]
				{
					new SqlParameter("@id", SeciliHastaID)
				};

				int result = DbHelper.ExecuteCommand(query, parameters);

				if (result > 0)
				{
					MessageBox.Show("Hasta Kaydı Başarıyla Silindi!", "Başarılı");
					HastaListesiniGetir();
					AlanlariTemizle();
				}
				else
				{
					MessageBox.Show("Silme işlemi başarısız oldu. Kayıt başka tablolarla ilişkili olabilir.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void dgv_Hastalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && e.RowIndex < dgv_Hastalar.Rows.Count - 1)
			{
				try
				{
					DataGridViewRow row = dgv_Hastalar.Rows[e.RowIndex];

					
					Func<string, string> safeGetString = (columnName) =>
						row.Cells[columnName].Value != DBNull.Value ? row.Cells[columnName].Value.ToString() : "";

				
					if (row.Cells["HastaID"].Value != DBNull.Value)
					{
						SeciliHastaID = Convert.ToInt32(row.Cells["HastaID"].Value);
					}
					else
					{
						SeciliHastaID = -1;
						return;
					}

					txt_TC.Text = safeGetString("TC_Kimlik_No");
					txt_Ad.Text = safeGetString("Ad");
					txt_Soyad.Text = safeGetString("Soyad");
					txt_Telefon.Text = safeGetString("Telefon");
					txt_Adres.Text = safeGetString("Adres");

					object dogumTarihiObj = row.Cells["DogumTarihi"].Value;
					if (dogumTarihiObj != DBNull.Value && dogumTarihiObj is DateTime)
					{
						dtp_DogumTarihi.Value = (DateTime)dogumTarihiObj;
					}
					else
					{
						dtp_DogumTarihi.Value = DateTime.Today;
					}

					string cinsiyet = safeGetString("Cinsiyet");
					if (cinsiyet == "Kadın") rb_Kadin.Checked = true;
					else if (cinsiyet == "Erkek") rb_Erkek.Checked = true;
					else { rb_Kadin.Checked = false; rb_Erkek.Checked = false; }

				}
				catch (Exception ex)
				{
					MessageBox.Show("Veri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}