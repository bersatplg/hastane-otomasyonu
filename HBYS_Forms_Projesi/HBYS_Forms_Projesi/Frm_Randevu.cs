using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Randevu : Form
	{
		private int SeciliHastaID = -1;
		private int SeciliDoktorID = -1;

		public Frm_Randevu()
		{
			InitializeComponent();
			dtp_RandevuTarih.MinDate = DateTime.Today; 
		}

		private void Frm_Randevu_Load(object sender, EventArgs e)
		{

			dgv_Randevular.DataBindingComplete += dgv_Randevular_DataBindingComplete;
			cmb_Klinik.SelectedIndexChanged += cmb_Klinik_SelectedIndexChanged;
			cmb_Doktor.SelectedIndexChanged += cmb_Doktor_SelectedIndexChanged;

			KlinikComboBoxDoldur();

			RandevuListesiniGetir();

			Ortala();
		}

		private void Frm_Randevu_Resize(object sender, EventArgs e)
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

		private void KlinikComboBoxDoldur()
		{

			string query = @"SELECT DISTINCT Bolum 
                             FROM Personel 
                             WHERE Bolum IS NOT NULL 
                             AND Bolum <> '' 
                             ORDER BY Bolum ASC";

			DataTable dt = DbHelper.GetData(query);

			cmb_Klinik.DataSource = dt;
			cmb_Klinik.DisplayMember = "Bolum"; 
			cmb_Klinik.ValueMember = "Bolum";   

			cmb_Klinik.SelectedIndex = -1;
		}

		private void DoktorComboBoxDoldur(string bolumAdi)
		{
		
			string query = @"SELECT PersonelID, Ad + ' ' + Soyad AS AdSoyad 
                             FROM Personel 
                             WHERE Bolum = @bolum 
                             AND (Unvan LIKE '%Doktor%' OR Unvan LIKE '%Dr%')";

			SqlParameter[] parameters = { new SqlParameter("@bolum", bolumAdi) };
			DataTable dt = DbHelper.GetData(query, parameters);

			if (dt.Rows.Count > 0)
			{
				cmb_Doktor.DataSource = dt;
				cmb_Doktor.DisplayMember = "AdSoyad";
				cmb_Doktor.ValueMember = "PersonelID";

				cmb_Doktor.SelectedIndex = 0;
				SeciliDoktorID = Convert.ToInt32(dt.Rows[0]["PersonelID"]);
			}
			else
			{

				cmb_Doktor.DataSource = null;
				cmb_Doktor.Items.Clear();
				SeciliDoktorID = -1;
			}
		}

		private void RandevuListesiniGetir(int doktorId = -1, DateTime? tarih = null)
		{
			string query = @"
                SELECT 
                    r.RandevuID, 
                    h.TC_Kimlik_No,
                    h.Ad + ' ' + h.Soyad AS HastaAdiSoyadi, 
                    p.Ad + ' ' + p.Soyad AS DoktorAdiSoyadi,
                    r.RandevuTarihiSaat,
                    r.OdaNo,
                    r.Durum
                FROM Randevu r
                INNER JOIN Hasta h ON r.HastaID = h.HastaID
                INNER JOIN Personel p ON r.DoktorID = p.PersonelID
                WHERE 1=1 ";

			if (doktorId != -1) query += $" AND r.DoktorID = {doktorId}";
			if (tarih.HasValue) query += $" AND CAST(r.RandevuTarihiSaat AS DATE) = @tarih";

			query += " ORDER BY r.RandevuTarihiSaat DESC";

			SqlParameter[] prms = tarih.HasValue ? new SqlParameter[] { new SqlParameter("@tarih", tarih.Value.Date) } : null;

			dgv_Randevular.DataSource = null;
			dgv_Randevular.DataSource = DbHelper.GetData(query, prms);

			if (dgv_Randevular.Columns.Contains("RandevuID")) dgv_Randevular.Columns["RandevuID"].Visible = false;
		}

		private void dgv_Randevular_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			if (dgv_Randevular.Rows.Count == 0) return;

			dgv_Randevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			dgv_Randevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv_Randevular.RowHeadersVisible = false;
			dgv_Randevular.EnableHeadersVisualStyles = false;
			dgv_Randevular.RowTemplate.Height = 30;

			dgv_Randevular.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
			dgv_Randevular.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgv_Randevular.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
			dgv_Randevular.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Randevular.ColumnHeadersHeight = 40;

			foreach (DataGridViewColumn col in dgv_Randevular.Columns)
			{
				col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}

			if (dgv_Randevular.Columns.Contains("HastaAdiSoyadi"))
			{
				dgv_Randevular.Columns["HastaAdiSoyadi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv_Randevular.Columns["HastaAdiSoyadi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_Randevular.Columns["HastaAdiSoyadi"].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
			}
			if (dgv_Randevular.Columns.Contains("DoktorAdiSoyadi"))
			{
				dgv_Randevular.Columns["DoktorAdiSoyadi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv_Randevular.Columns["DoktorAdiSoyadi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dgv_Randevular.Columns["DoktorAdiSoyadi"].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
			}

			string[] fitCols = { "TC_Kimlik_No", "RandevuTarihiSaat", "OdaNo", "Durum" };
			foreach (string s in fitCols)
			{
				if (dgv_Randevular.Columns.Contains(s))
					dgv_Randevular.Columns[s].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			}

			if (dgv_Randevular.Columns.Contains("TC_Kimlik_No")) dgv_Randevular.Columns["TC_Kimlik_No"].HeaderText = "T.C. No";
			if (dgv_Randevular.Columns.Contains("HastaAdiSoyadi")) dgv_Randevular.Columns["HastaAdiSoyadi"].HeaderText = "Hasta Adı Soyadı";
			if (dgv_Randevular.Columns.Contains("DoktorAdiSoyadi")) dgv_Randevular.Columns["DoktorAdiSoyadi"].HeaderText = "Doktor";
			if (dgv_Randevular.Columns.Contains("RandevuTarihiSaat")) dgv_Randevular.Columns["RandevuTarihiSaat"].HeaderText = "Tarih ve Saat";
			if (dgv_Randevular.Columns.Contains("OdaNo")) dgv_Randevular.Columns["OdaNo"].HeaderText = "Oda";
			if (dgv_Randevular.Columns.Contains("Durum")) dgv_Randevular.Columns["Durum"].HeaderText = "Durum";
		}

		private void btn_HastaBul_Click(object sender, EventArgs e)
		{
			if (txt_HastaTC.Text.Length != 11)
			{
				MessageBox.Show("T.C. Kimlik No 11 haneli olmalıdır.", "Hata");
				return;
			}

			string query = "SELECT HastaID, Ad, Soyad FROM Hasta WHERE TC_Kimlik_No = @tc";
			SqlParameter[] p = { new SqlParameter("@tc", txt_HastaTC.Text) };
			DataTable dt = DbHelper.GetData(query, p);

			if (dt.Rows.Count > 0)
			{
				SeciliHastaID = Convert.ToInt32(dt.Rows[0]["HastaID"]);
				MessageBox.Show($"Hasta Seçildi: {dt.Rows[0]["Ad"]} {dt.Rows[0]["Soyad"]}", "Bilgi");
			}
			else
			{
				SeciliHastaID = -1;
				MessageBox.Show("Kayıt bulunamadı.", "Uyarı");
			}
		}

		private void btn_RandevuKaydet_Click(object sender, EventArgs e)
		{
			if (SeciliHastaID == -1)
			{
				MessageBox.Show("Lütfen önce hasta seçiniz.", "Uyarı");
				return;
			}
			if (SeciliDoktorID == -1)
			{
				MessageBox.Show("Lütfen doktor seçiniz.", "Uyarı");
				return;
			}
			if (string.IsNullOrWhiteSpace(txt_Saat.Text))
			{
				MessageBox.Show("Lütfen saat giriniz.", "Uyarı");
				return;
			}

			string saatMetni = txt_Saat.Text.Replace('.', ':');
			DateTime randevuTarihiSaat;

			try
			{
				randevuTarihiSaat = dtp_RandevuTarih.Value.Date.Add(TimeSpan.Parse(saatMetni));
			}
			catch
			{
				MessageBox.Show("Lütfen saati 'SS:DD' formatında giriniz (Örn: 09:30)", "Format Hatası");
				return;
			}

			string cakismaQuery = "SELECT RandevuID FROM Randevu WHERE DoktorID = @dID AND RandevuTarihiSaat = @tarih";
			SqlParameter[] cp = {
				new SqlParameter("@dID", SeciliDoktorID),
				new SqlParameter("@tarih", randevuTarihiSaat)
			};

			if (DbHelper.GetData(cakismaQuery, cp).Rows.Count > 0)
			{
				MessageBox.Show("Bu doktora, bu saatte zaten randevu verilmiş!", "Çakışma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string query = @"INSERT INTO Randevu (HastaID, DoktorID, RandevuTarihiSaat, Durum, OdaNo) 
                             VALUES (@hid, @did, @tarih, 'Onaylandı', 'A101')";

			SqlParameter[] sp = {
				new SqlParameter("@hid", SeciliHastaID),
				new SqlParameter("@did", SeciliDoktorID),
				new SqlParameter("@tarih", randevuTarihiSaat)
			};

			if (DbHelper.ExecuteCommand(query, sp) > 0)
			{
				MessageBox.Show("Randevu oluşturuldu.", "Başarılı");
				RandevuListesiniGetir();
			}
		}

		private void btn_RandevuSil_Click(object sender, EventArgs e)
		{
			if (dgv_Randevular.SelectedRows.Count == 0)
			{
				MessageBox.Show("Lütfen listeden bir randevu seçiniz.", "Uyarı");
				return;
			}

			if (MessageBox.Show("Randevuyu iptal etmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				int rID = Convert.ToInt32(dgv_Randevular.SelectedRows[0].Cells["RandevuID"].Value);
				string query = "UPDATE Randevu SET Durum = 'İptal' WHERE RandevuID = @id";
				SqlParameter[] p = { new SqlParameter("@id", rID) };

				if (DbHelper.ExecuteCommand(query, p) > 0)
				{
					MessageBox.Show("İşlem tamamlandı.");
					RandevuListesiniGetir();
				}
			}
		}


		private void cmb_Klinik_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_Klinik.SelectedValue != null)
			{
				string secilenBolum = cmb_Klinik.SelectedValue.ToString();
				DoktorComboBoxDoldur(secilenBolum);
			}
		}

		private void cmb_Doktor_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmb_Doktor.SelectedValue != null && int.TryParse(cmb_Doktor.SelectedValue.ToString(), out int id))
			{
				SeciliDoktorID = id;
			}
		}
	}
}