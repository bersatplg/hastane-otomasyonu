using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms.DataVisualization.Charting;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Yonetici : Form
	{
		public Frm_Yonetici()
		{
			InitializeComponent();
		}

		private void Frm_Yonetici_Load(object sender, EventArgs e)
		{

			tab_Main.Appearance = TabAppearance.FlatButtons;
			tab_Main.ItemSize = new Size(0, 1);
			tab_Main.SizeMode = TabSizeMode.Fixed;
			IstatistikleriGuncelle();
			DashboardVerileriniGetir();
			GrafikSayfasiHazirlik();

			if (lbl_Baslik != null) lbl_Baslik.Text = "GENEL BAKIŞ VE İSTATİSTİKLER";
		}
		private void Frm_Yonetici_Activated(object sender, EventArgs e)
		{
			IstatistikleriGuncelle();
		}
		private void TabloyuYerlestir(DataGridView dgv, int ustBosluk)
		{
			if (dgv == null) return;

		
			dgv.Anchor = AnchorStyles.None; 
			dgv.Location = new Point(20, ustBosluk); 

			if (dgv.Parent != null)
			{
				dgv.Width = dgv.Parent.ClientSize.Width - 40; 
				dgv.Height = dgv.Parent.ClientSize.Height - ustBosluk - 20; 
			}

			dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			dgv.BackgroundColor = Color.White;
			dgv.BorderStyle = BorderStyle.None;
			dgv.RowHeadersVisible = false;
			dgv.EnableHeadersVisualStyles = false;

			dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94); 
			dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold); 
			dgv.ColumnHeadersHeight = 50; 
			dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

	
			dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11); 
			dgv.DefaultCellStyle.Padding = new Padding(5);
			dgv.RowTemplate.Height = 45; 

			dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); 
			dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219); 
			dgv.DefaultCellStyle.SelectionForeColor = Color.White;

		
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

			dgv.BringToFront(); 
		}

		private void Navigasyon(int tabIndex, string baslik)
		{
			if (tab_Main.TabPages.Count > tabIndex) tab_Main.SelectedIndex = tabIndex;
			if (lbl_Baslik != null) lbl_Baslik.Text = baslik;
		}

		private void btn_Dashboard_Click(object sender, EventArgs e) { Navigasyon(0, "GENEL BAKIŞ VE İSTATİSTİKLER"); DashboardVerileriniGetir(); }
		private void btn_PersonelYonetimi_Click(object sender, EventArgs e) { Navigasyon(1, "PERSONEL YÖNETİMİ"); PersonelListesiniGetir(); }
		private void btn_PoliklinikTanim_Click(object sender, EventArgs e) { Navigasyon(2, "POLİKLİNİK VE BÖLÜM TANIMLARI"); PoliklinikListesiniGetir(); }
		private void btn_SistemLoglari_Click(object sender, EventArgs e) { Navigasyon(3, "SİSTEM LOGLARI"); LoglariGetir(); }
		private void btn_Grafikler_Click(object sender, EventArgs e) { Navigasyon(4, "POLİKLİNİK VE HASTA GRAFİKLERİ"); GrafikleriCiz(); }


		private void PersonelListesiniGetir()
		{
			Control[] controls = this.Controls.Find("dgv_YoneticiPersonel", true);
			if (controls.Length == 0) return;
			DataGridView dgv = (DataGridView)controls[0];

			string sql = "SELECT PersonelID, TC_Kimlik_No, Ad, Soyad, Unvan, Bolum, Telefon, EPosta, GirisTarihi, AktifMi FROM Personel ORDER BY Ad ASC";
			dgv.DataSource = DbHelper.GetData(sql);

			if (dgv.Columns.Contains("PersonelID")) dgv.Columns["PersonelID"].Visible = false;

			TabloyuYerlestir(dgv, 150);
		}

		private void btn_SifreSifirla_Click(object sender, EventArgs e) => IslemYap("dgv_YoneticiPersonel", (id) =>
		{ DbHelper.ExecuteCommand($"UPDATE Personel SET Sifre_Hash='1234' WHERE PersonelID={id}"); MessageBox.Show("Şifre sıfırlandı: 1234"); });

		private void btn_YetkiDegistir_Click(object sender, EventArgs e) => IslemYap("dgv_YoneticiPersonel", (id) => {
			bool aktif = Convert.ToBoolean(((DataGridView)this.Controls.Find("dgv_YoneticiPersonel", true)[0]).SelectedRows[0].Cells["AktifMi"].Value);
			DbHelper.ExecuteCommand($"UPDATE Personel SET AktifMi={(aktif ? 0 : 1)} WHERE PersonelID={id}");
			PersonelListesiniGetir();
		});

		private void btn_KartAc_Click(object sender, EventArgs e)
		{ if (KontrolBul("dgv_YoneticiPersonel")?.SelectedRows.Count > 0) new Frm_Personel().Show(); else MessageBox.Show("Lütfen personel seçin."); }

		private void txt_PersonelAra_TextChanged(object sender, EventArgs e)
		{
			TextBox txt = sender as TextBox;
			if (txt == null) return;
			Control[] controls = this.Controls.Find("dgv_YoneticiPersonel", true);
			if (controls.Length == 0) return;
			string sql = "SELECT PersonelID, TC_Kimlik_No, Ad, Soyad, Unvan, Bolum, Telefon, EPosta, GirisTarihi, AktifMi FROM Personel WHERE Ad LIKE @ara OR Soyad LIKE @ara";
			((DataGridView)controls[0]).DataSource = DbHelper.GetData(sql, new SqlParameter[] { new SqlParameter("@ara", "%" + txt.Text + "%") });
		}

		private void PoliklinikListesiniGetir()
		{
			Control[] controls = this.Controls.Find("dgv_Poliklinik", true);
			if (controls.Length == 0) return;
			DataGridView dgv = (DataGridView)controls[0];

	
			string sql = "SELECT * FROM Kategori WHERE KategoriAdi NOT IN ('İlaçlar', 'Tıbbi Sarf Malzeme', 'Cihaz ve Demirbaş', 'Demirbaş ve Cihazlar', 'Laboratuvar', 'Tıbbi Sarf Malzemesi')";
			dgv.DataSource = DbHelper.GetData(sql);
			if (dgv.Columns.Contains("KategoriID")) dgv.Columns["KategoriID"].Visible = false;

			TabloyuYerlestir(dgv, 150);
		}

		private void btn_BolumEkle_Click(object sender, EventArgs e)
		{
			Control[] txts = this.Controls.Find("txt_BolumAdi", true);
			if (txts.Length > 0 && !string.IsNullOrWhiteSpace(((TextBox)txts[0]).Text))
			{
				DbHelper.ExecuteCommand($"INSERT INTO Kategori (KategoriAdi) VALUES ('{((TextBox)txts[0]).Text}')");
				MessageBox.Show("Bölüm eklendi."); ((TextBox)txts[0]).Clear(); PoliklinikListesiniGetir();
			}
		}
		private void btn_BolumSil_Click(object sender, EventArgs e) => IslemYap("dgv_Poliklinik", (id) => {
			try { DbHelper.ExecuteCommand($"DELETE FROM Kategori WHERE KategoriID={id}"); PoliklinikListesiniGetir(); }
			catch { MessageBox.Show("Silinemez, kullanımda."); }
		}, "KategoriID");


		private void LoglariGetir()
		{
			Control[] grid = this.Controls.Find("dgv_Loglar", true);
			if (grid.Length == 0) return;
			DataGridView dgv = (DataGridView)grid[0];

			string sql = "SELECT TOP 100 * FROM [bersatop_admin].[SistemLoglari] ORDER BY IslemTarihi DESC";
			dgv.DataSource = DbHelper.GetData(sql);

			if (dgv.Columns.Contains("LogID")) dgv.Columns["LogID"].Visible = false;

			TabloyuYerlestir(dgv, 180);
		}

		private void btn_Filtrele_Click(object sender, EventArgs e)
		{
			Control[] dtpBas = this.Controls.Find("dtp_Baslangic", true);
			Control[] dtpBit = this.Controls.Find("dtp_Bitis", true);

			if (dtpBas.Length > 0 && dtpBit.Length > 0)
			{
				DateTime bas = ((DateTimePicker)dtpBas[0]).Value.Date;
				DateTime bit = ((DateTimePicker)dtpBit[0]).Value.Date.AddDays(1);

				string sql = "SELECT * FROM [bersatop_admin].[SistemLoglari] WHERE IslemTarihi >= @b AND IslemTarihi < @s ORDER BY IslemTarihi DESC";
				Control[] grid = this.Controls.Find("dgv_Loglar", true);
				if (grid.Length > 0)
				((DataGridView)grid[0]).DataSource = DbHelper.GetData(sql, new SqlParameter[] { new SqlParameter("@b", bas), new SqlParameter("@s", bit) });
			}
		}
		private void btn_Temizle_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Tüm loglar silinsin mi?", "Uyarı", MessageBoxButtons.YesNo)==DialogResult.Yes)
			{
				DbHelper.ExecuteCommand("TRUNCATE TABLE [bersatop_admin].[SistemLoglari]");
				LoglariGetir();
			}
		}
		private void GrafikSayfasiHazirlik()
		{
			Control[] combos = this.Controls.Find("cmb_GrafikSure", true);
			if (combos.Length > 0)
			{
				ComboBox cmb = (ComboBox)combos[0];
				cmb.SelectedIndexChanged -= Cmb_GrafikSure_SelectedIndexChanged;
				cmb.Items.Clear();
				cmb.Items.AddRange(new object[] { "Günlük", "Haftalık", "Aylık" });
				cmb.SelectedIndex = 1;
				cmb.SelectedIndexChanged += Cmb_GrafikSure_SelectedIndexChanged;
			}
			TarihKutulariniAyarla();
		}

		private void Cmb_GrafikSure_SelectedIndexChanged(object sender, EventArgs e) => TarihKutulariniAyarla();
		private void TarihKutulariniAyarla()
		{
			Control[] cmbs = this.Controls.Find("cmb_GrafikSure", true);
			Control[] dtpBas = this.Controls.Find("dtp_Baslangic", true);
			Control[] dtpBit = this.Controls.Find("dtp_Bitis", true);

			if (cmbs.Length > 0 && dtpBas.Length > 0 && dtpBit.Length > 0)
			{
				string secim = ((ComboBox)cmbs[0]).Text;
				DateTimePicker dt1 = (DateTimePicker)dtpBas[0];
				DateTimePicker dt2 = (DateTimePicker)dtpBit[0];
				dt2.Value = DateTime.Now;
				if (secim == "Günlük") dt1.Value = DateTime.Today;
				else if (secim == "Haftalık") dt1.Value = DateTime.Now.AddDays(-7);
				else if (secim == "Aylık") dt1.Value = DateTime.Now.AddMonths(-1);
			}
		}
		private void btn_GrafikGetir_Click(object sender, EventArgs e) => GrafikleriCiz();

		private void GrafikleriCiz()
		{
			Control[] charts = this.Controls.Find("chart_Poliklinik", true);
			if (charts.Length == 0) return;
			Chart chart = (Chart)charts[0];

			Control[] dtpBas = this.Controls.Find("dtp_Baslangic", true);
			Control[] dtpBit = this.Controls.Find("dtp_Bitis", true);
			DateTime bas = (dtpBas.Length > 0) ? ((DateTimePicker)dtpBas[0]).Value.Date : DateTime.Now.AddDays(-7);
			DateTime bit = (dtpBit.Length > 0) ? ((DateTimePicker)dtpBit[0]).Value.Date.AddDays(1) : DateTime.Now.AddDays(1);

			foreach (var series in chart.Series) series.Points.Clear();
			chart.Series.Clear();

			chart.BackColor = Color.WhiteSmoke;
			chart.ChartAreas[0].BackColor = Color.White;
			chart.ChartAreas[0].Area3DStyle.Enable3D = true;
			chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
			chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

			Series seri = new Series("Hastalar") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true };
			chart.Series.Add(seri);

			string sql = @"SELECT p.Bolum, COUNT(*) as Sayi FROM Randevu r INNER JOIN Personel p ON r.DoktorID = p.PersonelID WHERE r.RandevuTarihiSaat >= @bas AND r.RandevuTarihiSaat < @bit GROUP BY p.Bolum";
			DataTable dt = DbHelper.GetData(sql, new SqlParameter[] { new SqlParameter("@bas", bas), new SqlParameter("@bit", bit) });

			foreach (DataRow dr in dt.Rows)
			{
				int i = seri.Points.AddXY(dr["Bolum"].ToString(), dr["Sayi"]);
				seri.Points[i].Color = GetColorByDepartment(dr["Bolum"].ToString());
			}
			if (dt.Rows.Count == 0) chart.Titles.Clear();
		}

		private Color GetColorByDepartment(string bolum)
		{
			switch (bolum)
			{
				case "Dahiliye": return Color.FromArgb(41, 128, 185);
				case "Kardiyoloji": return Color.FromArgb(192, 57, 43);
				case "Göz Hastalıkları": return Color.FromArgb(142, 68, 173);
				case "Ortopedi": return Color.FromArgb(39, 174, 96);
				default: return Color.Orange;
			}
		}

		private void DashboardVerileriniGetir()
		{
			try
			{
				if (lbl_SayiHasta != null) lbl_SayiHasta.Text = DbHelper.GetData("SELECT COUNT(*) FROM Hasta").Rows[0][0].ToString();
				if (lbl_randevusayisi != null) lbl_randevusayisi.Text = DbHelper.GetData("SELECT COUNT(*) FROM Randevu WHERE CAST(RandevuTarihiSaat AS DATE) = CAST(GETDATE() AS DATE)").Rows[0][0].ToString();
				if (lbl_stokSayi != null) lbl_stokSayi.Text = DbHelper.GetData("SELECT COUNT(*) FROM Personel WHERE AktifMi = 1").Rows[0][0].ToString();
				if (lbl_personelSayi != null) lbl_personelSayi.Text = DbHelper.GetData("SELECT COUNT(*) FROM Stok").Rows[0][0].ToString();
			}
			catch { }
		}
		private DataGridView KontrolBul(string name) { Control[] c = this.Controls.Find(name, true); return c.Length > 0 ? (DataGridView)c[0] : null; }
		private void IslemYap(string gridName, Action<string> action, string idCol = "PersonelID")
		{
			DataGridView dgv = KontrolBul(gridName);
			if (dgv != null && dgv.SelectedRows.Count > 0) action(dgv.SelectedRows[0].Cells[idCol].Value.ToString());
			else MessageBox.Show("Seçim yapınız.");
		}
		private void IstatistikleriGuncelle()
		{
			try
			{

				string queryStok = "SELECT COUNT(*) FROM Stok";
				DataTable dtStok = DbHelper.GetData(queryStok);

				if (dtStok.Rows.Count > 0)
				{

					lbl_stokSayi.Text = dtStok.Rows[0][0].ToString();
					lbl_Stok_sayi.Text = "TOPLAM STOK/ÜRÜN";
				}
				else
				{
					lbl_stokSayi.Text = "0";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hata: " + ex.Message);
			}
		}
	}
}