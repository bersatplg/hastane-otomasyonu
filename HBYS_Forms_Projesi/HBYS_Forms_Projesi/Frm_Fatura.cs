using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Fatura : Form
	{
		private int SeciliHastaID = -1;
		private int SeciliFaturaID = -1;

		public Frm_Fatura()
		{
			InitializeComponent();
		}

		private void Frm_Fatura_Load(object sender, EventArgs e)
		{
			FaturaListesiniGetir();
			OdemeComboBoxDoldur();
			Ortala();
		}

		private void Frm_Fatura_Resize(object sender, EventArgs e)
		{
			Ortala();
		}

		private void Ortala()
		{
			if (this.Controls.ContainsKey("pnl_Orta"))
			{
				Control pnl = this.Controls["pnl_Orta"];
				pnl.Left = (this.ClientSize.Width - pnl.Width) / 2;
				pnl.Top = (this.ClientSize.Height - pnl.Height) / 3;
			}
		}

		private void OdemeComboBoxDoldur()
		{
			cmb_OdemeDurumu.Items.Clear();
			cmb_OdemeDurumu.Items.AddRange(new string[] { "Ödendi", "Ödenmedi", "İptal" });
			cmb_OdemeDurumu.SelectedIndex = 0;

			cmb_OdemeTuru.Items.Clear();
			cmb_OdemeTuru.Items.AddRange(new string[] { "Nakit", "Kredi Kartı", "Havale/EFT", "SGK" });
			cmb_OdemeTuru.SelectedIndex = 0;
		}

		private void FaturaListesiniGetir()
		{
			string query = @"
                SELECT 
                    f.FaturaID, 
                    h.TC_Kimlik_No,
                    h.Ad + ' ' + h.Soyad AS HastaAdiSoyadi, 
                    f.ToplamTutar, 
                    f.OdemeDurumu, 
                    f.OdemeTuru,
                    f.FaturaTarihi,
                    f.HastaID
                FROM Fatura f
                INNER JOIN Hasta h ON f.HastaID = h.HastaID
                ORDER BY f.FaturaTarihi DESC";

			dgv_Faturalar.DataSource = DbHelper.GetData(query);

			if (dgv_Faturalar.Columns.Contains("FaturaID")) dgv_Faturalar.Columns["FaturaID"].Visible = false;
			if (dgv_Faturalar.Columns.Contains("HastaID")) dgv_Faturalar.Columns["HastaID"].Visible = false;
		}

		private void AlanlariTemizle()
		{
			txt_HastaTC.Clear();
			txt_ToplamTutar.Clear();
			cmb_OdemeDurumu.SelectedIndex = 0;
			cmb_OdemeTuru.SelectedIndex = 0;
			dtp_FaturaTarihi.Value = DateTime.Now;
			SeciliHastaID = -1;
			SeciliFaturaID = -1;
		}

		private void btn_HastaBilgiGetir_Click(object sender, EventArgs e)
		{
			if (txt_HastaTC.Text.Length != 11)
			{
				MessageBox.Show("T.C. Kimlik Numarası 11 haneli olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			string query = "SELECT HastaID, Ad, Soyad FROM Hasta WHERE TC_Kimlik_No = @tc";
			SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@tc", txt_HastaTC.Text) };
			DataTable dt = DbHelper.GetData(query, parameters);

			if (dt.Rows.Count > 0)
			{
				SeciliHastaID = Convert.ToInt32(dt.Rows[0]["HastaID"]);
				MessageBox.Show($"Hasta Seçildi: {dt.Rows[0]["Ad"]} {dt.Rows[0]["Soyad"]}", "Hasta Bulundu", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				SeciliHastaID = -1;
				MessageBox.Show("Bu T.C. numarasına ait hasta kaydı bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btn_FaturaKes_Click(object sender, EventArgs e)
		{
			if (SeciliHastaID == -1)
			{
				MessageBox.Show("Lütfen önce T.C. Kimlik No girip 'Hasta Bilgilerini Getir' butonuna basınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!decimal.TryParse(txt_ToplamTutar.Text, out decimal toplamTutar))
			{
				MessageBox.Show("Lütfen geçerli bir tutar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			int personelID = 1; 
			string query = @"
                INSERT INTO Fatura (HastaID, FaturaTarihi, ToplamTutar, OdemeDurumu, OdemeTuru, FaturaKesilen_PersonelID) 
                VALUES (@hastaId, @tarih, @tutar, @durum, @turu, @personelId)";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@hastaId", SeciliHastaID),
				new SqlParameter("@tarih", dtp_FaturaTarihi.Value.Date),
				new SqlParameter("@tutar", toplamTutar),
				new SqlParameter("@durum", cmb_OdemeDurumu.Text),
				new SqlParameter("@turu", cmb_OdemeTuru.Text),
				new SqlParameter("@personelId", personelID)
			};

			int result = DbHelper.ExecuteCommand(query, parameters);
			if (result > 0)
			{
				MessageBox.Show("Fatura başarıyla oluşturuldu.", "Başarılı");
				FaturaListesiniGetir();
				AlanlariTemizle();
			}
		}

		private void dgv_Faturalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			DataGridViewRow row = dgv_Faturalar.Rows[e.RowIndex];

			if (row.Cells["FaturaID"].Value != DBNull.Value)
				SeciliFaturaID = Convert.ToInt32(row.Cells["FaturaID"].Value);

			if (row.Cells["HastaID"].Value != DBNull.Value)
				SeciliHastaID = Convert.ToInt32(row.Cells["HastaID"].Value);

			txt_HastaTC.Text = row.Cells["TC_Kimlik_No"].Value.ToString();
			txt_ToplamTutar.Text = row.Cells["ToplamTutar"].Value.ToString();

			cmb_OdemeDurumu.Text = row.Cells["OdemeDurumu"].Value.ToString();
			cmb_OdemeTuru.Text = row.Cells["OdemeTuru"].Value.ToString();

			if (row.Cells["FaturaTarihi"].Value != DBNull.Value)
			{
				dtp_FaturaTarihi.Value = Convert.ToDateTime(row.Cells["FaturaTarihi"].Value);
			}
		}


		private void btn_Guncelle_Click(object sender, EventArgs e)
		{
			if (SeciliFaturaID == -1)
			{
				MessageBox.Show("Lütfen güncellemek için listeden bir fatura seçiniz (Çift Tıklayın).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!decimal.TryParse(txt_ToplamTutar.Text, out decimal toplamTutar))
			{
				MessageBox.Show("Geçerli bir tutar giriniz.", "Hata");
				return;
			}

			string query = @"
                UPDATE Fatura SET 
                    ToplamTutar = @tutar, 
                    OdemeDurumu = @durum, 
                    OdemeTuru = @turu,
                    FaturaTarihi = @tarih
                WHERE FaturaID = @id";

			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tutar", toplamTutar),
				new SqlParameter("@durum", cmb_OdemeDurumu.Text),
				new SqlParameter("@turu", cmb_OdemeTuru.Text),
				new SqlParameter("@tarih", dtp_FaturaTarihi.Value.Date),
				new SqlParameter("@id", SeciliFaturaID),
			};

			int result = DbHelper.ExecuteCommand(query, parameters);
			if (result > 0)
			{
				MessageBox.Show("Fatura bilgileri güncellendi.", "Başarılı");
				FaturaListesiniGetir();
				AlanlariTemizle();
			}
		}
	}
}