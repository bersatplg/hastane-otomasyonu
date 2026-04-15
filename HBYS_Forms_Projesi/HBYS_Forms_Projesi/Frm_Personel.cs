using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Personel : Form
	{
		public int SeciliPersonelID { get; private set; } = -1;

		public Frm_Personel()
		{
			InitializeComponent();
		}

		private void Frm_Personel_Load(object sender, EventArgs e)
		{
			dgv_Personel.DataBindingComplete += dgv_Personel_DataBindingComplete;


			BolumleriGetir();

	
			PersonelListesiniGetir();

	
			Ortala();
		}

		private void Frm_Personel_Resize(object sender, EventArgs e)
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


		private void BolumleriGetir()
		{

			string sql = @"
                SELECT KategoriAdi 
                FROM Kategori 
                WHERE KategoriAdi NOT IN 
                ('İlaçlar', 'Tıbbi Sarf Malzeme', 'Cihaz ve Demirbaş', 
                 'Demirbaş ve Cihazlar', 'Laboratuvar', 'Tıbbi Sarf Malzemesi')
                ORDER BY KategoriAdi ASC";

			DataTable dt = DbHelper.GetData(sql);

			Control[] cmbs = this.Controls.Find("cmb_Bolum", true);
			if (cmbs.Length > 0)
			{
				ComboBox cmb = (ComboBox)cmbs[0];
				cmb.DataSource = dt;
				cmb.DisplayMember = "KategoriAdi";
				cmb.ValueMember = "KategoriAdi";
				cmb.SelectedIndex = -1;
			}
		}

		private void PersonelListesiniGetir(string aramaMetni = "")
		{
			string query = @"
                SELECT 
                    PersonelID, 
                    TC_Kimlik_No, 
                    Ad, 
                    Soyad, 
                    Unvan,
                    Bolum, 
                    Telefon, 
                    EPosta, 
                    GirisTarihi, 
                    AktifMi, 
                    Maas 
                FROM Personel 
                ORDER BY GirisTarihi DESC";

			if (!string.IsNullOrEmpty(aramaMetni))
			{
				query = "SELECT * FROM Personel WHERE Ad LIKE @search OR Soyad LIKE @search";
			}

			SqlParameter[] parameters = string.IsNullOrEmpty(aramaMetni) ? null : new SqlParameter[]
			{
				new SqlParameter("@search", $"%{aramaMetni}%")
			};

			dgv_Personel.DataSource = null;
			dgv_Personel.DataSource = DbHelper.GetData(query, parameters);

			if (dgv_Personel.Columns.Contains("PersonelID"))
				dgv_Personel.Columns["PersonelID"].Visible = false;
		}

		private void dgv_Personel_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			if (dgv_Personel.Rows.Count == 0) return;
			dgv_Personel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			dgv_Personel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv_Personel.RowHeadersVisible = false;
			dgv_Personel.EnableHeadersVisualStyles = false;
			dgv_Personel.RowTemplate.Height = 30;

			dgv_Personel.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
			dgv_Personel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgv_Personel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
			dgv_Personel.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Personel.ColumnHeadersHeight = 40;

			foreach (DataGridViewColumn col in dgv_Personel.Columns)
			{
				col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}

			string[] solaYaslanacaklar = { "Ad", "Soyad", "Unvan", "Bolum", "EPosta" };
			foreach (string s in solaYaslanacaklar)
			{
				if (dgv_Personel.Columns.Contains(s))
				{
					dgv_Personel.Columns[s].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_Personel.Columns[s].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
				}
			}

			if (dgv_Personel.Columns.Contains("Maas"))
			{
				dgv_Personel.Columns["Maas"].DefaultCellStyle.Format = "C2";
				dgv_Personel.Columns["Maas"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			string[] fitCols = { "TC_Kimlik_No", "Telefon", "GirisTarihi", "AktifMi", "Maas", "Unvan", "Bolum" };
			foreach (string s in fitCols)
			{
				if (dgv_Personel.Columns.Contains(s))
					dgv_Personel.Columns[s].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			}

			if (dgv_Personel.Columns.Contains("Ad")) dgv_Personel.Columns["Ad"].Width = 120;
			if (dgv_Personel.Columns.Contains("Soyad")) dgv_Personel.Columns["Soyad"].Width = 120;
			if (dgv_Personel.Columns.Contains("EPosta")) dgv_Personel.Columns["EPosta"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

			if (dgv_Personel.Columns.Contains("TC_Kimlik_No")) dgv_Personel.Columns["TC_Kimlik_No"].HeaderText = "T.C. No";
			if (dgv_Personel.Columns.Contains("Ad")) dgv_Personel.Columns["Ad"].HeaderText = "Ad";
			if (dgv_Personel.Columns.Contains("Soyad")) dgv_Personel.Columns["Soyad"].HeaderText = "Soyad";
			if (dgv_Personel.Columns.Contains("Unvan")) dgv_Personel.Columns["Unvan"].HeaderText = "Ünvan";
			if (dgv_Personel.Columns.Contains("Bolum")) dgv_Personel.Columns["Bolum"].HeaderText = "Bölüm/Klinik";
			if (dgv_Personel.Columns.Contains("Telefon")) dgv_Personel.Columns["Telefon"].HeaderText = "Telefon";
			if (dgv_Personel.Columns.Contains("EPosta")) dgv_Personel.Columns["EPosta"].HeaderText = "E-Posta Adresi";
			if (dgv_Personel.Columns.Contains("GirisTarihi")) dgv_Personel.Columns["GirisTarihi"].HeaderText = "İşe Giriş";
			if (dgv_Personel.Columns.Contains("AktifMi")) dgv_Personel.Columns["AktifMi"].HeaderText = "Aktif";
			if (dgv_Personel.Columns.Contains("Maas")) dgv_Personel.Columns["Maas"].HeaderText = "Maaş";
		}

		private void btn_Kaydet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txt_TC.Text) || string.IsNullOrWhiteSpace(txt_AdSoyad.Text) || string.IsNullOrWhiteSpace(txt_Gorev.Text))
			{
				MessageBox.Show("Zorunlu alanları doldurunuz.", "Uyarı");
				return;
			}

			string secilenBolum = "";
			Control[] cmbs = this.Controls.Find("cmb_Bolum", true);
			if (cmbs.Length > 0 && ((ComboBox)cmbs[0]).SelectedIndex != -1)
			{
				secilenBolum = ((ComboBox)cmbs[0]).Text;
			}

			decimal maas = 0.00m;
			decimal.TryParse(txt_Maas.Text, out maas);

			string[] adSoyadDizi = txt_AdSoyad.Text.Trim().Split(new char[] { ' ' }, 2);
			string ad = adSoyadDizi[0];
			string soyad = adSoyadDizi.Length > 1 ? adSoyadDizi[1] : ad;
			string kullaniciAdi = (ad.ToLower() + "." + soyad.ToLower()).Replace(" ", "");
			string sifreHash = "1234";

			string query = @"INSERT INTO Personel (TC_Kimlik_No, Ad, Soyad, Unvan, Bolum, KullaniciAdi, Sifre_Hash, EPosta, Telefon, GirisTarihi, AktifMi, Maas) 
                             VALUES (@tc, @ad, @soyad, @unvan, @bolum, @kullaniciAdi, @sifreHash, @eposta, @telefon, @girisTarihi, @aktifMi, @maas)";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tc", txt_TC.Text),
				new SqlParameter("@ad", ad),
				new SqlParameter("@soyad", soyad),
				new SqlParameter("@unvan", txt_Gorev.Text),
				new SqlParameter("@bolum", secilenBolum),
				new SqlParameter("@kullaniciAdi", kullaniciAdi),
				new SqlParameter("@sifreHash", sifreHash),
				new SqlParameter("@eposta", txt_EPosta.Text),
				new SqlParameter("@telefon", txt_Telefon.Text),
				new SqlParameter("@girisTarihi", dtp_IseGirisTarihi.Value.Date),
				new SqlParameter("@aktifMi", true),
				new SqlParameter("@maas", maas)
			};

			if (DbHelper.ExecuteCommand(query, parameters) > 0)
			{
				MessageBox.Show("Personel Kaydedildi.");
				DbHelper.LogKaydet("Personel Ekleme", txt_AdSoyad.Text + " eklendi.");
				PersonelListesiniGetir();
				Temizle();
			}
		}

		private void btn_Guncelle_Click(object sender, EventArgs e)
		{
			if (SeciliPersonelID == -1) { MessageBox.Show("Personel seçiniz."); return; }

			string secilenBolum = "";
			Control[] cmbs = this.Controls.Find("cmb_Bolum", true);
			if (cmbs.Length > 0) secilenBolum = ((ComboBox)cmbs[0]).Text;

			string[] adSoyadDizi = txt_AdSoyad.Text.Trim().Split(new char[] { ' ' }, 2);
			string ad = adSoyadDizi[0];
			string soyad = adSoyadDizi.Length > 1 ? adSoyadDizi[1] : ad;

			decimal maas = 0.00m;
			decimal.TryParse(txt_Maas.Text, out maas);

			string query = @"UPDATE Personel SET TC_Kimlik_No=@tc, Ad=@ad, Soyad=@soyad, Unvan=@unvan, Bolum=@bolum, GirisTarihi=@girisTarihi, Maas=@maas, Telefon=@telefon, EPosta=@eposta WHERE PersonelID=@id";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tc", txt_TC.Text),
				new SqlParameter("@ad", ad),
				new SqlParameter("@soyad", soyad),
				new SqlParameter("@unvan", txt_Gorev.Text),
				new SqlParameter("@bolum", secilenBolum),
				new SqlParameter("@girisTarihi", dtp_IseGirisTarihi.Value.Date),
				new SqlParameter("@maas", maas),
				new SqlParameter("@telefon", txt_Telefon.Text),
				new SqlParameter("@eposta", txt_EPosta.Text),
				new SqlParameter("@id", SeciliPersonelID)
			};

			if (DbHelper.ExecuteCommand(query, parameters) > 0)
			{
				MessageBox.Show("Güncellendi.");
				DbHelper.LogKaydet("Personel Güncelleme", txt_AdSoyad.Text + " güncellendi.");
				PersonelListesiniGetir();
				Temizle();
			}
		}

		private void btn_Sil_Click(object sender, EventArgs e)
		{
			if (SeciliPersonelID == -1) { MessageBox.Show("Personel seçiniz."); return; }

			if (MessageBox.Show("Personeli pasifleştirmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				DbHelper.ExecuteCommand("UPDATE Personel SET AktifMi = 0 WHERE PersonelID = " + SeciliPersonelID);
				MessageBox.Show("Silindi (Pasif).");
				PersonelListesiniGetir();
				Temizle();
			}
		}

		private void dgv_Personel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgv_Personel.Rows[e.RowIndex];
				if (row.Cells["PersonelID"].Value != DBNull.Value)
					SeciliPersonelID = Convert.ToInt32(row.Cells["PersonelID"].Value);

				Func<string, string> GetVal = (colName) => dgv_Personel.Columns.Contains(colName) && row.Cells[colName].Value != DBNull.Value ? row.Cells[colName].Value.ToString() : "";

				txt_TC.Text = GetVal("TC_Kimlik_No");
				txt_AdSoyad.Text = (GetVal("Ad") + " " + GetVal("Soyad")).Trim();
				txt_Gorev.Text = GetVal("Unvan");
				txt_Telefon.Text = GetVal("Telefon");
				txt_EPosta.Text = GetVal("EPosta");
				txt_Maas.Text = GetVal("Maas");

				string bolum = GetVal("Bolum");
				Control[] cmbs = this.Controls.Find("cmb_Bolum", true);
				if (cmbs.Length > 0) ((ComboBox)cmbs[0]).Text = bolum;

				if (dgv_Personel.Columns.Contains("GirisTarihi") && row.Cells["GirisTarihi"].Value != DBNull.Value)
					dtp_IseGirisTarihi.Value = Convert.ToDateTime(row.Cells["GirisTarihi"].Value);
			}
		}

		private void Temizle()
		{
			txt_TC.Clear(); txt_AdSoyad.Clear(); txt_Gorev.Clear(); txt_Maas.Clear();
			txt_Telefon.Clear(); txt_EPosta.Clear(); dtp_IseGirisTarihi.Value = DateTime.Today;
			SeciliPersonelID = -1;
			Control[] cmbs = this.Controls.Find("cmb_Bolum", true);
			if (cmbs.Length > 0) ((ComboBox)cmbs[0]).SelectedIndex = -1;
		}
	}
}

