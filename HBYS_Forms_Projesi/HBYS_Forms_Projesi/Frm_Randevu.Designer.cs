namespace HBYS_Forms_Projesi
{
	partial class Frm_Randevu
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Randevu));
			this.lbl_HastaTC = new System.Windows.Forms.Label();
			this.txt_HastaTC = new System.Windows.Forms.TextBox();
			this.btn_HastaBul = new System.Windows.Forms.Button();
			this.lbl_Doktor = new System.Windows.Forms.Label();
			this.cmb_Doktor = new System.Windows.Forms.ComboBox();
			this.lbl_Klinik = new System.Windows.Forms.Label();
			this.cmb_Klinik = new System.Windows.Forms.ComboBox();
			this.lbl_Tarih = new System.Windows.Forms.Label();
			this.dtp_RandevuTarih = new System.Windows.Forms.DateTimePicker();
			this.lbl_Saat = new System.Windows.Forms.Label();
			this.txt_Saat = new System.Windows.Forms.TextBox();
			this.btn_RandevuKaydet = new System.Windows.Forms.Button();
			this.btn_RandevuSil = new System.Windows.Forms.Button();
			this.dgv_Randevular = new System.Windows.Forms.DataGridView();
			this.pnl_orta = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Randevular)).BeginInit();
			this.pnl_orta.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbl_HastaTC
			// 
			this.lbl_HastaTC.AutoSize = true;
			this.lbl_HastaTC.Location = new System.Drawing.Point(69, 92);
			this.lbl_HastaTC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_HastaTC.Name = "lbl_HastaTC";
			this.lbl_HastaTC.Size = new System.Drawing.Size(78, 13);
			this.lbl_HastaTC.TabIndex = 0;
			this.lbl_HastaTC.Text = "Hasta T.C. No:";
			// 
			// txt_HastaTC
			// 
			this.txt_HastaTC.Location = new System.Drawing.Point(148, 90);
			this.txt_HastaTC.Margin = new System.Windows.Forms.Padding(2);
			this.txt_HastaTC.Name = "txt_HastaTC";
			this.txt_HastaTC.Size = new System.Drawing.Size(96, 20);
			this.txt_HastaTC.TabIndex = 1;
			// 
			// btn_HastaBul
			// 
			this.btn_HastaBul.Location = new System.Drawing.Point(282, 84);
			this.btn_HastaBul.Margin = new System.Windows.Forms.Padding(2);
			this.btn_HastaBul.Name = "btn_HastaBul";
			this.btn_HastaBul.Size = new System.Drawing.Size(123, 32);
			this.btn_HastaBul.TabIndex = 2;
			this.btn_HastaBul.Text = "Hasta Bilgilerini Getir";
			this.btn_HastaBul.UseVisualStyleBackColor = true;
			this.btn_HastaBul.Click += new System.EventHandler(this.btn_HastaBul_Click);
			// 
			// lbl_Doktor
			// 
			this.lbl_Doktor.AutoSize = true;
			this.lbl_Doktor.Location = new System.Drawing.Point(69, 134);
			this.lbl_Doktor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Doktor.Name = "lbl_Doktor";
			this.lbl_Doktor.Size = new System.Drawing.Size(42, 13);
			this.lbl_Doktor.TabIndex = 3;
			this.lbl_Doktor.Text = "Doktor:";
			// 
			// cmb_Doktor
			// 
			this.cmb_Doktor.FormattingEnabled = true;
			this.cmb_Doktor.Location = new System.Drawing.Point(148, 134);
			this.cmb_Doktor.Margin = new System.Windows.Forms.Padding(2);
			this.cmb_Doktor.Name = "cmb_Doktor";
			this.cmb_Doktor.Size = new System.Drawing.Size(138, 21);
			this.cmb_Doktor.TabIndex = 4;
			// 
			// lbl_Klinik
			// 
			this.lbl_Klinik.AutoSize = true;
			this.lbl_Klinik.Location = new System.Drawing.Point(69, 183);
			this.lbl_Klinik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Klinik.Name = "lbl_Klinik";
			this.lbl_Klinik.Size = new System.Drawing.Size(69, 13);
			this.lbl_Klinik.TabIndex = 5;
			this.lbl_Klinik.Text = "Klinik/Bölüm:";
			// 
			// cmb_Klinik
			// 
			this.cmb_Klinik.FormattingEnabled = true;
			this.cmb_Klinik.Location = new System.Drawing.Point(148, 176);
			this.cmb_Klinik.Margin = new System.Windows.Forms.Padding(2);
			this.cmb_Klinik.Name = "cmb_Klinik";
			this.cmb_Klinik.Size = new System.Drawing.Size(138, 21);
			this.cmb_Klinik.TabIndex = 6;
			// 
			// lbl_Tarih
			// 
			this.lbl_Tarih.AutoSize = true;
			this.lbl_Tarih.Location = new System.Drawing.Point(69, 229);
			this.lbl_Tarih.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Tarih.Name = "lbl_Tarih";
			this.lbl_Tarih.Size = new System.Drawing.Size(83, 13);
			this.lbl_Tarih.TabIndex = 7;
			this.lbl_Tarih.Text = "Randevu Tarihi:";
			// 
			// dtp_RandevuTarih
			// 
			this.dtp_RandevuTarih.Location = new System.Drawing.Point(150, 224);
			this.dtp_RandevuTarih.Margin = new System.Windows.Forms.Padding(2);
			this.dtp_RandevuTarih.Name = "dtp_RandevuTarih";
			this.dtp_RandevuTarih.Size = new System.Drawing.Size(151, 20);
			this.dtp_RandevuTarih.TabIndex = 8;
			// 
			// lbl_Saat
			// 
			this.lbl_Saat.AutoSize = true;
			this.lbl_Saat.Location = new System.Drawing.Point(69, 270);
			this.lbl_Saat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Saat.Name = "lbl_Saat";
			this.lbl_Saat.Size = new System.Drawing.Size(81, 13);
			this.lbl_Saat.TabIndex = 9;
			this.lbl_Saat.Text = "Randevu Saati:";
			// 
			// txt_Saat
			// 
			this.txt_Saat.Location = new System.Drawing.Point(150, 265);
			this.txt_Saat.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Saat.Name = "txt_Saat";
			this.txt_Saat.Size = new System.Drawing.Size(76, 20);
			this.txt_Saat.TabIndex = 10;
			// 
			// btn_RandevuKaydet
			// 
			this.btn_RandevuKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_RandevuKaydet.ForeColor = System.Drawing.Color.Lime;
			this.btn_RandevuKaydet.Location = new System.Drawing.Point(68, 327);
			this.btn_RandevuKaydet.Margin = new System.Windows.Forms.Padding(2);
			this.btn_RandevuKaydet.Name = "btn_RandevuKaydet";
			this.btn_RandevuKaydet.Size = new System.Drawing.Size(89, 43);
			this.btn_RandevuKaydet.TabIndex = 11;
			this.btn_RandevuKaydet.Text = "Randevuyu Kaydet";
			this.btn_RandevuKaydet.UseVisualStyleBackColor = true;
			this.btn_RandevuKaydet.Click += new System.EventHandler(this.btn_RandevuKaydet_Click);
			// 
			// btn_RandevuSil
			// 
			this.btn_RandevuSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_RandevuSil.ForeColor = System.Drawing.Color.Red;
			this.btn_RandevuSil.Location = new System.Drawing.Point(161, 327);
			this.btn_RandevuSil.Margin = new System.Windows.Forms.Padding(2);
			this.btn_RandevuSil.Name = "btn_RandevuSil";
			this.btn_RandevuSil.Size = new System.Drawing.Size(94, 43);
			this.btn_RandevuSil.TabIndex = 12;
			this.btn_RandevuSil.Text = "Randevuyu Sil";
			this.btn_RandevuSil.UseVisualStyleBackColor = true;
			this.btn_RandevuSil.Click += new System.EventHandler(this.btn_RandevuSil_Click);
			// 
			// dgv_Randevular
			// 
			this.dgv_Randevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Randevular.Location = new System.Drawing.Point(427, 57);
			this.dgv_Randevular.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_Randevular.Name = "dgv_Randevular";
			this.dgv_Randevular.RowHeadersWidth = 51;
			this.dgv_Randevular.RowTemplate.Height = 24;
			this.dgv_Randevular.Size = new System.Drawing.Size(725, 352);
			this.dgv_Randevular.TabIndex = 13;
			// 
			// pnl_orta
			// 
			this.pnl_orta.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.pnl_orta.Controls.Add(this.btn_HastaBul);
			this.pnl_orta.Controls.Add(this.dgv_Randevular);
			this.pnl_orta.Controls.Add(this.lbl_HastaTC);
			this.pnl_orta.Controls.Add(this.btn_RandevuSil);
			this.pnl_orta.Controls.Add(this.txt_HastaTC);
			this.pnl_orta.Controls.Add(this.btn_RandevuKaydet);
			this.pnl_orta.Controls.Add(this.lbl_Doktor);
			this.pnl_orta.Controls.Add(this.txt_Saat);
			this.pnl_orta.Controls.Add(this.cmb_Doktor);
			this.pnl_orta.Controls.Add(this.lbl_Saat);
			this.pnl_orta.Controls.Add(this.lbl_Klinik);
			this.pnl_orta.Controls.Add(this.dtp_RandevuTarih);
			this.pnl_orta.Controls.Add(this.cmb_Klinik);
			this.pnl_orta.Controls.Add(this.lbl_Tarih);
			this.pnl_orta.Location = new System.Drawing.Point(188, 29);
			this.pnl_orta.Name = "pnl_orta";
			this.pnl_orta.Size = new System.Drawing.Size(1177, 570);
			this.pnl_orta.TabIndex = 14;
			// 
			// Frm_Randevu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1522, 611);
			this.Controls.Add(this.pnl_orta);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_Randevu";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Randevu ve Klinik Takvim Yönetimi";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_Randevu_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Randevular)).EndInit();
			this.pnl_orta.ResumeLayout(false);
			this.pnl_orta.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lbl_HastaTC;
		private System.Windows.Forms.TextBox txt_HastaTC;
		private System.Windows.Forms.Button btn_HastaBul;
		private System.Windows.Forms.Label lbl_Doktor;
		private System.Windows.Forms.ComboBox cmb_Doktor;
		private System.Windows.Forms.Label lbl_Klinik;
		private System.Windows.Forms.ComboBox cmb_Klinik;
		private System.Windows.Forms.Label lbl_Tarih;
		private System.Windows.Forms.DateTimePicker dtp_RandevuTarih;
		private System.Windows.Forms.Label lbl_Saat;
		private System.Windows.Forms.TextBox txt_Saat;
		private System.Windows.Forms.Button btn_RandevuKaydet;
		private System.Windows.Forms.Button btn_RandevuSil;
		private System.Windows.Forms.DataGridView dgv_Randevular;
		private System.Windows.Forms.Panel pnl_orta;
	}
}