using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_TibbiKayit : Form
	{
		private int secilenRandevuID = -1;
		private string secilenHastaTC = "";

		public Frm_TibbiKayit()
		{
			InitializeComponent();
		}

		private void Frm_TibbiKayit_Load(object sender, EventArgs e)
		{
	
			this.WindowState = FormWindowState.Maximized;

		
			EkraniOrtala();


			dgv_Bekleyenler.DataBindingComplete += GridTasariminiUygula;
			dgv_Bekleyenler.CellDoubleClick += dgv_Bekleyenler_CellDoubleClick;

			BekleyenHastalariGetir();
		}

		private void EkraniOrtala()
		{
			int aradakiBosluk = 20;
			int toplamGenislik = grp_Liste.Width + grp_Muayene.Width + aradakiBosluk;
			int baslangicX = (this.ClientSize.Width - toplamGenislik) / 2;
			int baslangicY = (this.ClientSize.Height - grp_Liste.Height) / 2;

			grp_Liste.Location = new Point(baslangicX, baslangicY);
			grp_HastaBilgi.Location = new Point(baslangicX + grp_Liste.Width + aradakiBosluk, baslangicY);
			grp_Muayene.Location = new Point(baslangicX + grp_Liste.Width + aradakiBosluk, baslangicY + grp_HastaBilgi.Height + 10);
		}

		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			EkraniOrtala();
		}

		private void BekleyenHastalariGetir()
		{

			string sql = @" SELECT 
                    r.RandevuID,
                    r.RandevuTarihiSaat,
                    h.TC_Kimlik_No,
                    h.Ad + ' ' + h.Soyad AS HastaAdSoyad,
                    r.Durum
                FROM [dbo].[Randevu] r
                INNER JOIN [dbo].[Hasta] h ON r.HastaID = h.HastaID
                WHERE CAST(r.RandevuTarihiSaat AS DATE) = CAST(GETDATE() AS DATE)
                ORDER BY r.RandevuTarihiSaat ASC";

			DataTable dt = DbHelper.GetData(sql);
			dgv_Bekleyenler.DataSource = dt;

			if (dgv_Bekleyenler.Columns.Contains("RandevuID"))
				dgv_Bekleyenler.Columns["RandevuID"].Visible = false;
		}

		private void dgv_Bekleyenler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			DataGridViewRow row = dgv_Bekleyenler.Rows[e.RowIndex];

			if (row.Cells["RandevuID"].Value != DBNull.Value)
				secilenRandevuID = Convert.ToInt32(row.Cells["RandevuID"].Value);

			if (row.Cells["TC_Kimlik_No"].Value != DBNull.Value)
				secilenHastaTC = row.Cells["TC_Kimlik_No"].Value.ToString();

			txt_TC.Text = secilenHastaTC;
			txt_AdSoyad.Text = row.Cells["HastaAdSoyad"].Value.ToString();
			txt_Sikayet.Text = "Randevu Kaydı";

			txt_Tani.Text = "Akut Üst Solunum Yolu Enfeksiyonu";
			rtb_Recete.Text = "1. Parol 500mg Tablet (Sabah-Akşam)\n2. Bol sıvı tüketimi\n3. 3 gün istirahat";
		}

		private void btn_Kaydet_Click(object sender, EventArgs e)
		{
			if (secilenRandevuID == -1)
			{
				MessageBox.Show("Lütfen listeden bir hasta seçiniz.", "Uyarı");
				return;
			}

			if (string.IsNullOrWhiteSpace(txt_Tani.Text) || string.IsNullOrWhiteSpace(rtb_Recete.Text))
			{
				MessageBox.Show("Tanı ve Reçete alanları boş olamaz.", "Hata");
				return;
			}

			try
			{

				string sqlInsert = @"INSERT INTO [bersatop_admin].[TibbiKayitlar] 
                               (RandevuID, HastaTC, TaniBaslik, ReceptDetay, IslemTarihi) 
                               VALUES (@rid, @tc, @tani, @recete, GETDATE())";

				SqlParameter[] p = {
					new SqlParameter("@rid", secilenRandevuID),
					new SqlParameter("@tc", secilenHastaTC),
					new SqlParameter("@tani", txt_Tani.Text),
					new SqlParameter("@recete", rtb_Recete.Text)
				};

				int sonuc = DbHelper.ExecuteCommand(sqlInsert, p);

				if (sonuc > 0)
				{

					string sqlUpdate = "UPDATE [dbo].[Randevu] SET Durum = 'Muayene Oldu' WHERE RandevuID = @rid";
					SqlParameter[] p2 = { new SqlParameter("@rid", secilenRandevuID) };

					DbHelper.ExecuteCommand(sqlUpdate, p2);

					MessageBox.Show("Reçete oluşturuldu ve hasta durumu güncellendi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

					DbHelper.LogKaydet("Muayene", $"{txt_AdSoyad.Text} muayene edildi, durum güncellendi.");

					Temizle();
					BekleyenHastalariGetir();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hata: " + ex.Message);
			}
		}

		private void btn_Gecmis_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(secilenHastaTC))
			{
				MessageBox.Show("Lütfen hasta seçiniz.");
				return;
			}

			string sql = "SELECT IslemTarihi, TaniBaslik FROM [bersatop_admin].[TibbiKayitlar] WHERE HastaTC = @tc ORDER BY IslemTarihi DESC";
			SqlParameter[] p = { new SqlParameter("@tc", secilenHastaTC) };
			DataTable dt = DbHelper.GetData(sql, p);

			string msj = "--- GEÇMİŞ KAYITLAR ---\n\n";
			foreach (DataRow dr in dt.Rows)
			{
				msj += $"{dr["IslemTarihi"]} - {dr["TaniBaslik"]}\n";
			}
			if (dt.Rows.Count == 0) msj = "Kayıt bulunamadı.";

			MessageBox.Show(msj, "Geçmiş");
		}

		private void Temizle()
		{
			txt_TC.Clear();
			txt_AdSoyad.Clear();
			txt_Sikayet.Clear();
			txt_Tani.Clear();
			rtb_Recete.Clear();
			secilenRandevuID = -1;
			secilenHastaTC = "";
		}

		private void GridTasariminiUygula(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			DataGridView dgv = sender as DataGridView;
			if (dgv != null)
			{
				dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
				dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dgv.RowHeadersVisible = false;
				dgv.BackgroundColor = Color.White;
				dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
			}
		}
	}
}