namespace HBYS_Forms_Projesi
{
	partial class Frm_Yonetici
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
			System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
			System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Yonetici));
			this.pnl_Sidebar = new System.Windows.Forms.Panel();
			this.btn_Grafikler = new System.Windows.Forms.Button();
			this.btn_SistemLoglari = new System.Windows.Forms.Button();
			this.btn_PoliklinikTanim = new System.Windows.Forms.Button();
			this.btn_PersonelYonetimi = new System.Windows.Forms.Button();
			this.btn_Dashboard = new System.Windows.Forms.Button();
			this.pnl_header = new System.Windows.Forms.Panel();
			this.lbl_Baslik = new System.Windows.Forms.Label();
			this.tab_Main = new System.Windows.Forms.TabControl();
			this.tab_Ozet = new System.Windows.Forms.TabPage();
			this.pnl_CardStok = new System.Windows.Forms.Panel();
			this.lbl_personelSayi = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.pnl_CardPersonel = new System.Windows.Forms.Panel();
			this.lbl_stokSayi = new System.Windows.Forms.Label();
			this.lbl_Stok_sayi = new System.Windows.Forms.Label();
			this.pnl_CardRandevu = new System.Windows.Forms.Panel();
			this.lbl_randevusayisi = new System.Windows.Forms.Label();
			this.lbl_randevular = new System.Windows.Forms.Label();
			this.pnl_CardHasta = new System.Windows.Forms.Panel();
			this.lbl_SayiHasta = new System.Windows.Forms.Label();
			this.lbl_BaslikHasta = new System.Windows.Forms.Label();
			this.tab_Personel = new System.Windows.Forms.TabPage();
			this.pnl_PersonelUst = new System.Windows.Forms.Panel();
			this.btn_KartAc = new System.Windows.Forms.Button();
			this.btn_YetkiDegistir = new System.Windows.Forms.Button();
			this.btn_SifreSifirla = new System.Windows.Forms.Button();
			this.txt_PersonelAra = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.dgv_YoneticiPersonel = new System.Windows.Forms.DataGridView();
			this.tab_Poliklinik = new System.Windows.Forms.TabPage();
			this.pnl_PoliGiris = new System.Windows.Forms.Panel();
			this.btn_BolumSil = new System.Windows.Forms.Button();
			this.btn_BolumEkle = new System.Windows.Forms.Button();
			this.txt_BolumAdi = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.dgv_Poliklinik = new System.Windows.Forms.DataGridView();
			this.tab_Log = new System.Windows.Forms.TabPage();
			this.pnl_LogFiltre = new System.Windows.Forms.Panel();
			this.btn_LogTemizle = new System.Windows.Forms.Button();
			this.btn_Filtrele = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.dgv_Loglar = new System.Windows.Forms.DataGridView();
			this.tab_grafikler = new System.Windows.Forms.TabPage();
			this.dtp_Bitis = new System.Windows.Forms.DateTimePicker();
			this.dtp_Baslangic = new System.Windows.Forms.DateTimePicker();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.chart_Poliklinik = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.btn_GrafikGetir = new System.Windows.Forms.Button();
			this.cmb_GrafikSure = new System.Windows.Forms.ComboBox();
			this.label6 = new System.Windows.Forms.Label();
			this.pnl_Sidebar.SuspendLayout();
			this.pnl_header.SuspendLayout();
			this.tab_Main.SuspendLayout();
			this.tab_Ozet.SuspendLayout();
			this.pnl_CardStok.SuspendLayout();
			this.pnl_CardPersonel.SuspendLayout();
			this.pnl_CardRandevu.SuspendLayout();
			this.pnl_CardHasta.SuspendLayout();
			this.tab_Personel.SuspendLayout();
			this.pnl_PersonelUst.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_YoneticiPersonel)).BeginInit();
			this.tab_Poliklinik.SuspendLayout();
			this.pnl_PoliGiris.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Poliklinik)).BeginInit();
			this.tab_Log.SuspendLayout();
			this.pnl_LogFiltre.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Loglar)).BeginInit();
			this.tab_grafikler.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.chart_Poliklinik)).BeginInit();
			this.SuspendLayout();
			// 
			// pnl_Sidebar
			// 
			this.pnl_Sidebar.BackColor = System.Drawing.Color.Transparent;
			this.pnl_Sidebar.Controls.Add(this.btn_Grafikler);
			this.pnl_Sidebar.Controls.Add(this.btn_SistemLoglari);
			this.pnl_Sidebar.Controls.Add(this.btn_PoliklinikTanim);
			this.pnl_Sidebar.Controls.Add(this.btn_PersonelYonetimi);
			this.pnl_Sidebar.Controls.Add(this.btn_Dashboard);
			this.pnl_Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnl_Sidebar.Location = new System.Drawing.Point(0, 0);
			this.pnl_Sidebar.Name = "pnl_Sidebar";
			this.pnl_Sidebar.Size = new System.Drawing.Size(200, 716);
			this.pnl_Sidebar.TabIndex = 0;
			// 
			// btn_Grafikler
			// 
			this.btn_Grafikler.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Grafikler.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btn_Grafikler.Location = new System.Drawing.Point(1, 569);
			this.btn_Grafikler.Name = "btn_Grafikler";
			this.btn_Grafikler.Size = new System.Drawing.Size(197, 145);
			this.btn_Grafikler.TabIndex = 4;
			this.btn_Grafikler.Text = "Grafikler / Raporlar";
			this.btn_Grafikler.UseVisualStyleBackColor = true;
			this.btn_Grafikler.Click += new System.EventHandler(this.btn_Grafikler_Click);
			// 
			// btn_SistemLoglari
			// 
			this.btn_SistemLoglari.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_SistemLoglari.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btn_SistemLoglari.Location = new System.Drawing.Point(0, 431);
			this.btn_SistemLoglari.Name = "btn_SistemLoglari";
			this.btn_SistemLoglari.Size = new System.Drawing.Size(197, 145);
			this.btn_SistemLoglari.TabIndex = 3;
			this.btn_SistemLoglari.Text = "Sistem Logları";
			this.btn_SistemLoglari.UseVisualStyleBackColor = true;
			this.btn_SistemLoglari.Click += new System.EventHandler(this.btn_SistemLoglari_Click);
			// 
			// btn_PoliklinikTanim
			// 
			this.btn_PoliklinikTanim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_PoliklinikTanim.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btn_PoliklinikTanim.Location = new System.Drawing.Point(1, 286);
			this.btn_PoliklinikTanim.Name = "btn_PoliklinikTanim";
			this.btn_PoliklinikTanim.Size = new System.Drawing.Size(197, 145);
			this.btn_PoliklinikTanim.TabIndex = 2;
			this.btn_PoliklinikTanim.Text = "Poliklinik/Bölüm";
			this.btn_PoliklinikTanim.UseVisualStyleBackColor = true;
			this.btn_PoliklinikTanim.Click += new System.EventHandler(this.btn_PoliklinikTanim_Click);
			// 
			// btn_PersonelYonetimi
			// 
			this.btn_PersonelYonetimi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_PersonelYonetimi.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btn_PersonelYonetimi.Location = new System.Drawing.Point(3, 144);
			this.btn_PersonelYonetimi.Name = "btn_PersonelYonetimi";
			this.btn_PersonelYonetimi.Size = new System.Drawing.Size(197, 145);
			this.btn_PersonelYonetimi.TabIndex = 1;
			this.btn_PersonelYonetimi.Text = "Personel İşlemleri";
			this.btn_PersonelYonetimi.UseVisualStyleBackColor = true;
			this.btn_PersonelYonetimi.Click += new System.EventHandler(this.btn_PersonelYonetimi_Click);
			// 
			// btn_Dashboard
			// 
			this.btn_Dashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Dashboard.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btn_Dashboard.Location = new System.Drawing.Point(0, 3);
			this.btn_Dashboard.Name = "btn_Dashboard";
			this.btn_Dashboard.Size = new System.Drawing.Size(197, 145);
			this.btn_Dashboard.TabIndex = 0;
			this.btn_Dashboard.Text = "Genel Bakış / Özet";
			this.btn_Dashboard.UseVisualStyleBackColor = true;
			this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
			// 
			// pnl_header
			// 
			this.pnl_header.BackColor = System.Drawing.SystemColors.Control;
			this.pnl_header.Controls.Add(this.lbl_Baslik);
			this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_header.Location = new System.Drawing.Point(200, 0);
			this.pnl_header.Name = "pnl_header";
			this.pnl_header.Size = new System.Drawing.Size(619, 100);
			this.pnl_header.TabIndex = 1;
			// 
			// lbl_Baslik
			// 
			this.lbl_Baslik.AutoSize = true;
			this.lbl_Baslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Baslik.Location = new System.Drawing.Point(18, 27);
			this.lbl_Baslik.Name = "lbl_Baslik";
			this.lbl_Baslik.Size = new System.Drawing.Size(364, 29);
			this.lbl_Baslik.TabIndex = 0;
			this.lbl_Baslik.Text = "YÖNETİCİ KONTROL PANELİ";
			// 
			// tab_Main
			// 
			this.tab_Main.Controls.Add(this.tab_Ozet);
			this.tab_Main.Controls.Add(this.tab_Personel);
			this.tab_Main.Controls.Add(this.tab_Poliklinik);
			this.tab_Main.Controls.Add(this.tab_Log);
			this.tab_Main.Controls.Add(this.tab_grafikler);
			this.tab_Main.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tab_Main.Location = new System.Drawing.Point(200, 100);
			this.tab_Main.Name = "tab_Main";
			this.tab_Main.SelectedIndex = 0;
			this.tab_Main.Size = new System.Drawing.Size(619, 616);
			this.tab_Main.TabIndex = 2;
			// 
			// tab_Ozet
			// 
			this.tab_Ozet.Controls.Add(this.pnl_CardStok);
			this.tab_Ozet.Controls.Add(this.pnl_CardPersonel);
			this.tab_Ozet.Controls.Add(this.pnl_CardRandevu);
			this.tab_Ozet.Controls.Add(this.pnl_CardHasta);
			this.tab_Ozet.Location = new System.Drawing.Point(4, 22);
			this.tab_Ozet.Name = "tab_Ozet";
			this.tab_Ozet.Padding = new System.Windows.Forms.Padding(3);
			this.tab_Ozet.Size = new System.Drawing.Size(611, 590);
			this.tab_Ozet.TabIndex = 0;
			this.tab_Ozet.Text = "Özet";
			this.tab_Ozet.UseVisualStyleBackColor = true;
			// 
			// pnl_CardStok
			// 
			this.pnl_CardStok.BackColor = System.Drawing.Color.Red;
			this.pnl_CardStok.Controls.Add(this.lbl_personelSayi);
			this.pnl_CardStok.Controls.Add(this.label2);
			this.pnl_CardStok.Location = new System.Drawing.Point(342, 22);
			this.pnl_CardStok.Name = "pnl_CardStok";
			this.pnl_CardStok.Size = new System.Drawing.Size(250, 120);
			this.pnl_CardStok.TabIndex = 3;
			// 
			// lbl_personelSayi
			// 
			this.lbl_personelSayi.AutoSize = true;
			this.lbl_personelSayi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_personelSayi.Location = new System.Drawing.Point(186, 62);
			this.lbl_personelSayi.Name = "lbl_personelSayi";
			this.lbl_personelSayi.Size = new System.Drawing.Size(38, 45);
			this.lbl_personelSayi.TabIndex = 7;
			this.lbl_personelSayi.Text = "0";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.label2.Location = new System.Drawing.Point(27, 14);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(130, 17);
			this.label2.TabIndex = 6;
			this.label2.Text = "TOPLAM PERSONEL";
			// 
			// pnl_CardPersonel
			// 
			this.pnl_CardPersonel.BackColor = System.Drawing.Color.DarkOrange;
			this.pnl_CardPersonel.Controls.Add(this.lbl_stokSayi);
			this.pnl_CardPersonel.Controls.Add(this.lbl_Stok_sayi);
			this.pnl_CardPersonel.Location = new System.Drawing.Point(19, 306);
			this.pnl_CardPersonel.Name = "pnl_CardPersonel";
			this.pnl_CardPersonel.Size = new System.Drawing.Size(250, 120);
			this.pnl_CardPersonel.TabIndex = 2;
			// 
			// lbl_stokSayi
			// 
			this.lbl_stokSayi.AutoSize = true;
			this.lbl_stokSayi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_stokSayi.Location = new System.Drawing.Point(186, 62);
			this.lbl_stokSayi.Name = "lbl_stokSayi";
			this.lbl_stokSayi.Size = new System.Drawing.Size(38, 45);
			this.lbl_stokSayi.TabIndex = 5;
			this.lbl_stokSayi.Text = "0";
			// 
			// lbl_Stok_sayi
			// 
			this.lbl_Stok_sayi.AutoSize = true;
			this.lbl_Stok_sayi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Stok_sayi.ForeColor = System.Drawing.SystemColors.ControlText;
			this.lbl_Stok_sayi.Location = new System.Drawing.Point(27, 14);
			this.lbl_Stok_sayi.Name = "lbl_Stok_sayi";
			this.lbl_Stok_sayi.Size = new System.Drawing.Size(141, 17);
			this.lbl_Stok_sayi.TabIndex = 4;
			this.lbl_Stok_sayi.Text = "TOPLAM STOK/ÜRÜN";
			// 
			// pnl_CardRandevu
			// 
			this.pnl_CardRandevu.BackColor = System.Drawing.Color.Green;
			this.pnl_CardRandevu.Controls.Add(this.lbl_randevusayisi);
			this.pnl_CardRandevu.Controls.Add(this.lbl_randevular);
			this.pnl_CardRandevu.Location = new System.Drawing.Point(19, 162);
			this.pnl_CardRandevu.Name = "pnl_CardRandevu";
			this.pnl_CardRandevu.Size = new System.Drawing.Size(250, 120);
			this.pnl_CardRandevu.TabIndex = 1;
			// 
			// lbl_randevusayisi
			// 
			this.lbl_randevusayisi.AutoSize = true;
			this.lbl_randevusayisi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_randevusayisi.Location = new System.Drawing.Point(186, 62);
			this.lbl_randevusayisi.Name = "lbl_randevusayisi";
			this.lbl_randevusayisi.Size = new System.Drawing.Size(38, 45);
			this.lbl_randevusayisi.TabIndex = 3;
			this.lbl_randevusayisi.Text = "0";
			// 
			// lbl_randevular
			// 
			this.lbl_randevular.AutoSize = true;
			this.lbl_randevular.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_randevular.ForeColor = System.Drawing.SystemColors.ControlText;
			this.lbl_randevular.Location = new System.Drawing.Point(27, 14);
			this.lbl_randevular.Name = "lbl_randevular";
			this.lbl_randevular.Size = new System.Drawing.Size(160, 17);
			this.lbl_randevular.TabIndex = 2;
			this.lbl_randevular.Text = "BUGÜNKÜ RANDEVULAR";
			// 
			// pnl_CardHasta
			// 
			this.pnl_CardHasta.BackColor = System.Drawing.Color.PaleTurquoise;
			this.pnl_CardHasta.Controls.Add(this.lbl_SayiHasta);
			this.pnl_CardHasta.Controls.Add(this.lbl_BaslikHasta);
			this.pnl_CardHasta.Location = new System.Drawing.Point(19, 22);
			this.pnl_CardHasta.Name = "pnl_CardHasta";
			this.pnl_CardHasta.Size = new System.Drawing.Size(250, 120);
			this.pnl_CardHasta.TabIndex = 0;
			// 
			// lbl_SayiHasta
			// 
			this.lbl_SayiHasta.AutoSize = true;
			this.lbl_SayiHasta.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_SayiHasta.Location = new System.Drawing.Point(177, 65);
			this.lbl_SayiHasta.Name = "lbl_SayiHasta";
			this.lbl_SayiHasta.Size = new System.Drawing.Size(38, 45);
			this.lbl_SayiHasta.TabIndex = 1;
			this.lbl_SayiHasta.Text = "0";
			// 
			// lbl_BaslikHasta
			// 
			this.lbl_BaslikHasta.AutoSize = true;
			this.lbl_BaslikHasta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_BaslikHasta.ForeColor = System.Drawing.SystemColors.ControlText;
			this.lbl_BaslikHasta.Location = new System.Drawing.Point(18, 17);
			this.lbl_BaslikHasta.Name = "lbl_BaslikHasta";
			this.lbl_BaslikHasta.Size = new System.Drawing.Size(108, 17);
			this.lbl_BaslikHasta.TabIndex = 0;
			this.lbl_BaslikHasta.Text = "TOPLAM HASTA";
			// 
			// tab_Personel
			// 
			this.tab_Personel.Controls.Add(this.pnl_PersonelUst);
			this.tab_Personel.Controls.Add(this.dgv_YoneticiPersonel);
			this.tab_Personel.Location = new System.Drawing.Point(4, 22);
			this.tab_Personel.Name = "tab_Personel";
			this.tab_Personel.Padding = new System.Windows.Forms.Padding(3);
			this.tab_Personel.Size = new System.Drawing.Size(611, 590);
			this.tab_Personel.TabIndex = 1;
			this.tab_Personel.Text = "Personel";
			this.tab_Personel.UseVisualStyleBackColor = true;
			// 
			// pnl_PersonelUst
			// 
			this.pnl_PersonelUst.Controls.Add(this.btn_KartAc);
			this.pnl_PersonelUst.Controls.Add(this.btn_YetkiDegistir);
			this.pnl_PersonelUst.Controls.Add(this.btn_SifreSifirla);
			this.pnl_PersonelUst.Controls.Add(this.txt_PersonelAra);
			this.pnl_PersonelUst.Controls.Add(this.label1);
			this.pnl_PersonelUst.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_PersonelUst.Location = new System.Drawing.Point(3, 3);
			this.pnl_PersonelUst.Name = "pnl_PersonelUst";
			this.pnl_PersonelUst.Size = new System.Drawing.Size(605, 100);
			this.pnl_PersonelUst.TabIndex = 1;
			// 
			// btn_KartAc
			// 
			this.btn_KartAc.BackColor = System.Drawing.Color.Green;
			this.btn_KartAc.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_KartAc.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_KartAc.Location = new System.Drawing.Point(274, 52);
			this.btn_KartAc.Name = "btn_KartAc";
			this.btn_KartAc.Size = new System.Drawing.Size(123, 32);
			this.btn_KartAc.TabIndex = 4;
			this.btn_KartAc.Text = "Kartı Aç";
			this.btn_KartAc.UseVisualStyleBackColor = false;
			this.btn_KartAc.Click += new System.EventHandler(this.btn_KartAc_Click);
			// 
			// btn_YetkiDegistir
			// 
			this.btn_YetkiDegistir.BackColor = System.Drawing.Color.RoyalBlue;
			this.btn_YetkiDegistir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_YetkiDegistir.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_YetkiDegistir.Location = new System.Drawing.Point(145, 52);
			this.btn_YetkiDegistir.Name = "btn_YetkiDegistir";
			this.btn_YetkiDegistir.Size = new System.Drawing.Size(123, 32);
			this.btn_YetkiDegistir.TabIndex = 3;
			this.btn_YetkiDegistir.Text = "Yetki Değiştir";
			this.btn_YetkiDegistir.UseVisualStyleBackColor = false;
			this.btn_YetkiDegistir.Click += new System.EventHandler(this.btn_YetkiDegistir_Click);
			// 
			// btn_SifreSifirla
			// 
			this.btn_SifreSifirla.BackColor = System.Drawing.Color.Yellow;
			this.btn_SifreSifirla.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_SifreSifirla.ForeColor = System.Drawing.Color.Black;
			this.btn_SifreSifirla.Location = new System.Drawing.Point(16, 52);
			this.btn_SifreSifirla.Name = "btn_SifreSifirla";
			this.btn_SifreSifirla.Size = new System.Drawing.Size(123, 32);
			this.btn_SifreSifirla.TabIndex = 2;
			this.btn_SifreSifirla.Text = "Şifre Sıfırla";
			this.btn_SifreSifirla.UseVisualStyleBackColor = false;
			this.btn_SifreSifirla.Click += new System.EventHandler(this.btn_SifreSifirla_Click);
			// 
			// txt_PersonelAra
			// 
			this.txt_PersonelAra.Location = new System.Drawing.Point(130, 16);
			this.txt_PersonelAra.Name = "txt_PersonelAra";
			this.txt_PersonelAra.Size = new System.Drawing.Size(135, 20);
			this.txt_PersonelAra.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label1.Location = new System.Drawing.Point(13, 19);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(110, 18);
			this.label1.TabIndex = 0;
			this.label1.Text = "Personel Ara:";
			// 
			// dgv_YoneticiPersonel
			// 
			this.dgv_YoneticiPersonel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_YoneticiPersonel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_YoneticiPersonel.Location = new System.Drawing.Point(3, 3);
			this.dgv_YoneticiPersonel.Name = "dgv_YoneticiPersonel";
			this.dgv_YoneticiPersonel.Size = new System.Drawing.Size(605, 584);
			this.dgv_YoneticiPersonel.TabIndex = 0;
			// 
			// tab_Poliklinik
			// 
			this.tab_Poliklinik.Controls.Add(this.pnl_PoliGiris);
			this.tab_Poliklinik.Controls.Add(this.dgv_Poliklinik);
			this.tab_Poliklinik.Location = new System.Drawing.Point(4, 22);
			this.tab_Poliklinik.Name = "tab_Poliklinik";
			this.tab_Poliklinik.Padding = new System.Windows.Forms.Padding(3);
			this.tab_Poliklinik.Size = new System.Drawing.Size(611, 590);
			this.tab_Poliklinik.TabIndex = 2;
			this.tab_Poliklinik.Text = "Poliklinik";
			this.tab_Poliklinik.UseVisualStyleBackColor = true;
			// 
			// pnl_PoliGiris
			// 
			this.pnl_PoliGiris.Controls.Add(this.btn_BolumSil);
			this.pnl_PoliGiris.Controls.Add(this.btn_BolumEkle);
			this.pnl_PoliGiris.Controls.Add(this.txt_BolumAdi);
			this.pnl_PoliGiris.Controls.Add(this.label3);
			this.pnl_PoliGiris.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnl_PoliGiris.Location = new System.Drawing.Point(3, 3);
			this.pnl_PoliGiris.Name = "pnl_PoliGiris";
			this.pnl_PoliGiris.Size = new System.Drawing.Size(200, 584);
			this.pnl_PoliGiris.TabIndex = 1;
			// 
			// btn_BolumSil
			// 
			this.btn_BolumSil.BackColor = System.Drawing.Color.Red;
			this.btn_BolumSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_BolumSil.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_BolumSil.Location = new System.Drawing.Point(100, 70);
			this.btn_BolumSil.Name = "btn_BolumSil";
			this.btn_BolumSil.Size = new System.Drawing.Size(87, 44);
			this.btn_BolumSil.TabIndex = 3;
			this.btn_BolumSil.Text = "Seçileni Sil";
			this.btn_BolumSil.UseVisualStyleBackColor = false;
			this.btn_BolumSil.Click += new System.EventHandler(this.btn_BolumSil_Click);
			// 
			// btn_BolumEkle
			// 
			this.btn_BolumEkle.BackColor = System.Drawing.Color.Green;
			this.btn_BolumEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_BolumEkle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_BolumEkle.Location = new System.Drawing.Point(7, 70);
			this.btn_BolumEkle.Name = "btn_BolumEkle";
			this.btn_BolumEkle.Size = new System.Drawing.Size(87, 44);
			this.btn_BolumEkle.TabIndex = 2;
			this.btn_BolumEkle.Text = "Ekle";
			this.btn_BolumEkle.UseVisualStyleBackColor = false;
			this.btn_BolumEkle.Click += new System.EventHandler(this.btn_BolumEkle_Click);
			// 
			// txt_BolumAdi
			// 
			this.txt_BolumAdi.Location = new System.Drawing.Point(16, 39);
			this.txt_BolumAdi.Name = "txt_BolumAdi";
			this.txt_BolumAdi.Size = new System.Drawing.Size(146, 20);
			this.txt_BolumAdi.TabIndex = 1;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label3.Location = new System.Drawing.Point(3, 19);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(81, 16);
			this.label3.TabIndex = 0;
			this.label3.Text = "Bölüm Adı:";
			// 
			// dgv_Poliklinik
			// 
			this.dgv_Poliklinik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Poliklinik.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_Poliklinik.Location = new System.Drawing.Point(3, 3);
			this.dgv_Poliklinik.Name = "dgv_Poliklinik";
			this.dgv_Poliklinik.Size = new System.Drawing.Size(605, 584);
			this.dgv_Poliklinik.TabIndex = 0;
			// 
			// tab_Log
			// 
			this.tab_Log.Controls.Add(this.pnl_LogFiltre);
			this.tab_Log.Controls.Add(this.dgv_Loglar);
			this.tab_Log.Location = new System.Drawing.Point(4, 22);
			this.tab_Log.Name = "tab_Log";
			this.tab_Log.Padding = new System.Windows.Forms.Padding(3);
			this.tab_Log.Size = new System.Drawing.Size(611, 590);
			this.tab_Log.TabIndex = 3;
			this.tab_Log.Text = "Loglar";
			this.tab_Log.UseVisualStyleBackColor = true;
			// 
			// pnl_LogFiltre
			// 
			this.pnl_LogFiltre.Controls.Add(this.btn_LogTemizle);
			this.pnl_LogFiltre.Controls.Add(this.btn_Filtrele);
			this.pnl_LogFiltre.Controls.Add(this.label5);
			this.pnl_LogFiltre.Controls.Add(this.label4);
			this.pnl_LogFiltre.Controls.Add(this.dateTimePicker2);
			this.pnl_LogFiltre.Controls.Add(this.dateTimePicker1);
			this.pnl_LogFiltre.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnl_LogFiltre.Location = new System.Drawing.Point(3, 3);
			this.pnl_LogFiltre.Name = "pnl_LogFiltre";
			this.pnl_LogFiltre.Size = new System.Drawing.Size(605, 100);
			this.pnl_LogFiltre.TabIndex = 1;
			// 
			// btn_LogTemizle
			// 
			this.btn_LogTemizle.BackColor = System.Drawing.Color.RosyBrown;
			this.btn_LogTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_LogTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_LogTemizle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_LogTemizle.Location = new System.Drawing.Point(521, 18);
			this.btn_LogTemizle.Name = "btn_LogTemizle";
			this.btn_LogTemizle.Size = new System.Drawing.Size(89, 65);
			this.btn_LogTemizle.TabIndex = 7;
			this.btn_LogTemizle.Text = "Tüm Geçmişi Temizle";
			this.btn_LogTemizle.UseVisualStyleBackColor = false;
			this.btn_LogTemizle.Click += new System.EventHandler(this.btn_Temizle_Click);
			// 
			// btn_Filtrele
			// 
			this.btn_Filtrele.BackColor = System.Drawing.Color.Purple;
			this.btn_Filtrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_Filtrele.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Filtrele.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.btn_Filtrele.Location = new System.Drawing.Point(386, 20);
			this.btn_Filtrele.Name = "btn_Filtrele";
			this.btn_Filtrele.Size = new System.Drawing.Size(89, 65);
			this.btn_Filtrele.TabIndex = 6;
			this.btn_Filtrele.Text = "Filtrele";
			this.btn_Filtrele.UseVisualStyleBackColor = false;
			this.btn_Filtrele.Click += new System.EventHandler(this.btn_Filtrele_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label5.Location = new System.Drawing.Point(26, 45);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(80, 18);
			this.label5.TabIndex = 5;
			this.label5.Text = "Bitiş Tarihi:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label4.Location = new System.Drawing.Point(26, 19);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(116, 18);
			this.label4.TabIndex = 3;
			this.label4.Text = "Başlangıç Tarihi:";
			// 
			// dateTimePicker2
			// 
			this.dateTimePicker2.Location = new System.Drawing.Point(148, 45);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
			this.dateTimePicker2.TabIndex = 4;
			// 
			// dateTimePicker1
			// 
			this.dateTimePicker1.Location = new System.Drawing.Point(148, 19);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
			this.dateTimePicker1.TabIndex = 2;
			// 
			// dgv_Loglar
			// 
			this.dgv_Loglar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Loglar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_Loglar.Location = new System.Drawing.Point(3, 3);
			this.dgv_Loglar.Name = "dgv_Loglar";
			this.dgv_Loglar.Size = new System.Drawing.Size(605, 584);
			this.dgv_Loglar.TabIndex = 0;
			// 
			// tab_grafikler
			// 
			this.tab_grafikler.Controls.Add(this.dtp_Bitis);
			this.tab_grafikler.Controls.Add(this.dtp_Baslangic);
			this.tab_grafikler.Controls.Add(this.label8);
			this.tab_grafikler.Controls.Add(this.label7);
			this.tab_grafikler.Controls.Add(this.chart_Poliklinik);
			this.tab_grafikler.Controls.Add(this.btn_GrafikGetir);
			this.tab_grafikler.Controls.Add(this.cmb_GrafikSure);
			this.tab_grafikler.Controls.Add(this.label6);
			this.tab_grafikler.Location = new System.Drawing.Point(4, 22);
			this.tab_grafikler.Name = "tab_grafikler";
			this.tab_grafikler.Padding = new System.Windows.Forms.Padding(3);
			this.tab_grafikler.Size = new System.Drawing.Size(611, 590);
			this.tab_grafikler.TabIndex = 4;
			this.tab_grafikler.Text = "Grafikler";
			this.tab_grafikler.UseVisualStyleBackColor = true;
			// 
			// dtp_Bitis
			// 
			this.dtp_Bitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtp_Bitis.Location = new System.Drawing.Point(170, 93);
			this.dtp_Bitis.Name = "dtp_Bitis";
			this.dtp_Bitis.Size = new System.Drawing.Size(200, 20);
			this.dtp_Bitis.TabIndex = 7;
			// 
			// dtp_Baslangic
			// 
			this.dtp_Baslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtp_Baslangic.Location = new System.Drawing.Point(170, 67);
			this.dtp_Baslangic.Name = "dtp_Baslangic";
			this.dtp_Baslangic.Size = new System.Drawing.Size(200, 20);
			this.dtp_Baslangic.TabIndex = 6;
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label8.Location = new System.Drawing.Point(19, 89);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(89, 16);
			this.label8.TabIndex = 5;
			this.label8.Text = "Bitiş Tarihi :";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label7.Location = new System.Drawing.Point(19, 67);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(128, 16);
			this.label7.TabIndex = 4;
			this.label7.Text = "Başlangıç Tarihi :";
			// 
			// chart_Poliklinik
			// 
			chartArea1.Name = "ChartArea1";
			this.chart_Poliklinik.ChartAreas.Add(chartArea1);
			this.chart_Poliklinik.Dock = System.Windows.Forms.DockStyle.Bottom;
			legend1.Name = "Legend1";
			this.chart_Poliklinik.Legends.Add(legend1);
			this.chart_Poliklinik.Location = new System.Drawing.Point(3, 146);
			this.chart_Poliklinik.Name = "chart_Poliklinik";
			series1.ChartArea = "ChartArea1";
			series1.Legend = "Legend1";
			series1.Name = "Series1";
			this.chart_Poliklinik.Series.Add(series1);
			this.chart_Poliklinik.Size = new System.Drawing.Size(605, 441);
			this.chart_Poliklinik.TabIndex = 3;
			this.chart_Poliklinik.Text = "chart1";
			// 
			// btn_GrafikGetir
			// 
			this.btn_GrafikGetir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_GrafikGetir.Location = new System.Drawing.Point(297, 19);
			this.btn_GrafikGetir.Name = "btn_GrafikGetir";
			this.btn_GrafikGetir.Size = new System.Drawing.Size(148, 34);
			this.btn_GrafikGetir.TabIndex = 2;
			this.btn_GrafikGetir.Text = "Grafiği Göster";
			this.btn_GrafikGetir.UseVisualStyleBackColor = true;
			this.btn_GrafikGetir.Click += new System.EventHandler(this.btn_GrafikGetir_Click);
			// 
			// cmb_GrafikSure
			// 
			this.cmb_GrafikSure.FormattingEnabled = true;
			this.cmb_GrafikSure.Items.AddRange(new object[] {
            "Günlük",
            "Haftalık ",
            "Aylık"});
			this.cmb_GrafikSure.Location = new System.Drawing.Point(129, 22);
			this.cmb_GrafikSure.Name = "cmb_GrafikSure";
			this.cmb_GrafikSure.Size = new System.Drawing.Size(121, 21);
			this.cmb_GrafikSure.TabIndex = 1;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label6.Location = new System.Drawing.Point(16, 22);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(90, 16);
			this.label6.TabIndex = 0;
			this.label6.Text = "Süre Seçin :";
			// 
			// Frm_Yonetici
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(819, 716);
			this.Controls.Add(this.tab_Main);
			this.Controls.Add(this.pnl_header);
			this.Controls.Add(this.pnl_Sidebar);
			this.DoubleBuffered = true;
			this.Name = "Frm_Yonetici";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Yönetici Formu";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Activated += new System.EventHandler(this.Frm_Yonetici_Activated);
			this.Load += new System.EventHandler(this.Frm_Yonetici_Load);
			this.pnl_Sidebar.ResumeLayout(false);
			this.pnl_header.ResumeLayout(false);
			this.pnl_header.PerformLayout();
			this.tab_Main.ResumeLayout(false);
			this.tab_Ozet.ResumeLayout(false);
			this.pnl_CardStok.ResumeLayout(false);
			this.pnl_CardStok.PerformLayout();
			this.pnl_CardPersonel.ResumeLayout(false);
			this.pnl_CardPersonel.PerformLayout();
			this.pnl_CardRandevu.ResumeLayout(false);
			this.pnl_CardRandevu.PerformLayout();
			this.pnl_CardHasta.ResumeLayout(false);
			this.pnl_CardHasta.PerformLayout();
			this.tab_Personel.ResumeLayout(false);
			this.pnl_PersonelUst.ResumeLayout(false);
			this.pnl_PersonelUst.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_YoneticiPersonel)).EndInit();
			this.tab_Poliklinik.ResumeLayout(false);
			this.pnl_PoliGiris.ResumeLayout(false);
			this.pnl_PoliGiris.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Poliklinik)).EndInit();
			this.tab_Log.ResumeLayout(false);
			this.pnl_LogFiltre.ResumeLayout(false);
			this.pnl_LogFiltre.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Loglar)).EndInit();
			this.tab_grafikler.ResumeLayout(false);
			this.tab_grafikler.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.chart_Poliklinik)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnl_Sidebar;
		private System.Windows.Forms.Button btn_SistemLoglari;
		private System.Windows.Forms.Button btn_PoliklinikTanim;
		private System.Windows.Forms.Button btn_PersonelYonetimi;
		private System.Windows.Forms.Button btn_Dashboard;
		private System.Windows.Forms.Panel pnl_header;
		private System.Windows.Forms.Label lbl_Baslik;
		private System.Windows.Forms.TabControl tab_Main;
		private System.Windows.Forms.TabPage tab_Ozet;
		private System.Windows.Forms.TabPage tab_Personel;
		private System.Windows.Forms.Panel pnl_CardHasta;
		private System.Windows.Forms.Panel pnl_CardStok;
		private System.Windows.Forms.Panel pnl_CardPersonel;
		private System.Windows.Forms.Panel pnl_CardRandevu;
		private System.Windows.Forms.Label lbl_SayiHasta;
		private System.Windows.Forms.Label lbl_BaslikHasta;
		private System.Windows.Forms.Label lbl_personelSayi;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lbl_stokSayi;
		private System.Windows.Forms.Label lbl_Stok_sayi;
		private System.Windows.Forms.Label lbl_randevusayisi;
		private System.Windows.Forms.Label lbl_randevular;
		private System.Windows.Forms.DataGridView dgv_YoneticiPersonel;
		private System.Windows.Forms.TabPage tab_Poliklinik;
		private System.Windows.Forms.DataGridView dgv_Poliklinik;
		private System.Windows.Forms.TabPage tab_Log;
		private System.Windows.Forms.Panel pnl_PersonelUst;
		private System.Windows.Forms.Button btn_YetkiDegistir;
		private System.Windows.Forms.Button btn_SifreSifirla;
		private System.Windows.Forms.TextBox txt_PersonelAra;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dgv_Loglar;
		private System.Windows.Forms.Button btn_KartAc;
		private System.Windows.Forms.Panel pnl_PoliGiris;
		private System.Windows.Forms.TextBox txt_BolumAdi;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button btn_BolumSil;
		private System.Windows.Forms.Button btn_BolumEkle;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.DateTimePicker dateTimePicker2;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.DateTimePicker dateTimePicker1;
		private System.Windows.Forms.Panel pnl_LogFiltre;
		private System.Windows.Forms.Button btn_LogTemizle;
		private System.Windows.Forms.Button btn_Filtrele;
		private System.Windows.Forms.TabPage tab_grafikler;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.DataVisualization.Charting.Chart chart_Poliklinik;
		private System.Windows.Forms.Button btn_GrafikGetir;
		private System.Windows.Forms.ComboBox cmb_GrafikSure;
		private System.Windows.Forms.Button btn_Grafikler;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.DateTimePicker dtp_Bitis;
		private System.Windows.Forms.DateTimePicker dtp_Baslangic;
	}
}