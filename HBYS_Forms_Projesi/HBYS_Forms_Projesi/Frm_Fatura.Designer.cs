namespace HBYS_Forms_Projesi
{
	partial class Frm_Fatura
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Fatura));
			this.lbl_HastaTC = new System.Windows.Forms.Label();
			this.txt_HastaTC = new System.Windows.Forms.TextBox();
			this.btn_HastaBilgiGetir = new System.Windows.Forms.Button();
			this.lbl_ToplamTutar = new System.Windows.Forms.Label();
			this.txt_ToplamTutar = new System.Windows.Forms.TextBox();
			this.lbl_OdemeDurumu = new System.Windows.Forms.Label();
			this.cmb_OdemeDurumu = new System.Windows.Forms.ComboBox();
			this.cmb_OdemeTuru = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.lbl_FaturaTarihi = new System.Windows.Forms.Label();
			this.dtp_FaturaTarihi = new System.Windows.Forms.DateTimePicker();
			this.btn_FaturaKes = new System.Windows.Forms.Button();
			this.btn_Guncelle = new System.Windows.Forms.Button();
			this.dgv_Faturalar = new System.Windows.Forms.DataGridView();
			this.pnl_orta = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Faturalar)).BeginInit();
			this.pnl_orta.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbl_HastaTC
			// 
			this.lbl_HastaTC.AutoSize = true;
			this.lbl_HastaTC.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.lbl_HastaTC.Location = new System.Drawing.Point(44, 67);
			this.lbl_HastaTC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_HastaTC.Name = "lbl_HastaTC";
			this.lbl_HastaTC.Size = new System.Drawing.Size(78, 13);
			this.lbl_HastaTC.TabIndex = 0;
			this.lbl_HastaTC.Text = "Hasta T.C. No:";
			// 
			// txt_HastaTC
			// 
			this.txt_HastaTC.Location = new System.Drawing.Point(198, 60);
			this.txt_HastaTC.Margin = new System.Windows.Forms.Padding(2);
			this.txt_HastaTC.Name = "txt_HastaTC";
			this.txt_HastaTC.Size = new System.Drawing.Size(92, 20);
			this.txt_HastaTC.TabIndex = 1;
			// 
			// btn_HastaBilgiGetir
			// 
			this.btn_HastaBilgiGetir.Location = new System.Drawing.Point(313, 56);
			this.btn_HastaBilgiGetir.Margin = new System.Windows.Forms.Padding(2);
			this.btn_HastaBilgiGetir.Name = "btn_HastaBilgiGetir";
			this.btn_HastaBilgiGetir.Size = new System.Drawing.Size(212, 26);
			this.btn_HastaBilgiGetir.TabIndex = 2;
			this.btn_HastaBilgiGetir.Text = "Hasta Bilgilerini Getir";
			this.btn_HastaBilgiGetir.UseVisualStyleBackColor = true;
			this.btn_HastaBilgiGetir.Click += new System.EventHandler(this.btn_HastaBilgiGetir_Click);
			// 
			// lbl_ToplamTutar
			// 
			this.lbl_ToplamTutar.AutoSize = true;
			this.lbl_ToplamTutar.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.lbl_ToplamTutar.Location = new System.Drawing.Point(44, 99);
			this.lbl_ToplamTutar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_ToplamTutar.Name = "lbl_ToplamTutar";
			this.lbl_ToplamTutar.Size = new System.Drawing.Size(95, 13);
			this.lbl_ToplamTutar.TabIndex = 3;
			this.lbl_ToplamTutar.Text = "Toplam Tutar (TL):";
			// 
			// txt_ToplamTutar
			// 
			this.txt_ToplamTutar.Location = new System.Drawing.Point(198, 95);
			this.txt_ToplamTutar.Margin = new System.Windows.Forms.Padding(2);
			this.txt_ToplamTutar.Name = "txt_ToplamTutar";
			this.txt_ToplamTutar.Size = new System.Drawing.Size(92, 20);
			this.txt_ToplamTutar.TabIndex = 4;
			// 
			// lbl_OdemeDurumu
			// 
			this.lbl_OdemeDurumu.AutoSize = true;
			this.lbl_OdemeDurumu.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.lbl_OdemeDurumu.Location = new System.Drawing.Point(44, 127);
			this.lbl_OdemeDurumu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_OdemeDurumu.Name = "lbl_OdemeDurumu";
			this.lbl_OdemeDurumu.Size = new System.Drawing.Size(84, 13);
			this.lbl_OdemeDurumu.TabIndex = 5;
			this.lbl_OdemeDurumu.Text = "Ödeme Durumu:";
			// 
			// cmb_OdemeDurumu
			// 
			this.cmb_OdemeDurumu.FormattingEnabled = true;
			this.cmb_OdemeDurumu.Location = new System.Drawing.Point(198, 122);
			this.cmb_OdemeDurumu.Margin = new System.Windows.Forms.Padding(2);
			this.cmb_OdemeDurumu.Name = "cmb_OdemeDurumu";
			this.cmb_OdemeDurumu.Size = new System.Drawing.Size(92, 21);
			this.cmb_OdemeDurumu.TabIndex = 6;
			// 
			// cmb_OdemeTuru
			// 
			this.cmb_OdemeTuru.FormattingEnabled = true;
			this.cmb_OdemeTuru.Location = new System.Drawing.Point(198, 159);
			this.cmb_OdemeTuru.Margin = new System.Windows.Forms.Padding(2);
			this.cmb_OdemeTuru.Name = "cmb_OdemeTuru";
			this.cmb_OdemeTuru.Size = new System.Drawing.Size(92, 21);
			this.cmb_OdemeTuru.TabIndex = 8;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.label1.Location = new System.Drawing.Point(44, 167);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 13);
			this.label1.TabIndex = 9;
			this.label1.Text = "Ödeme Türü:";
			// 
			// lbl_FaturaTarihi
			// 
			this.lbl_FaturaTarihi.AutoSize = true;
			this.lbl_FaturaTarihi.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.lbl_FaturaTarihi.Location = new System.Drawing.Point(426, 117);
			this.lbl_FaturaTarihi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_FaturaTarihi.Name = "lbl_FaturaTarihi";
			this.lbl_FaturaTarihi.Size = new System.Drawing.Size(69, 13);
			this.lbl_FaturaTarihi.TabIndex = 10;
			this.lbl_FaturaTarihi.Text = "Fatura Tarihi:";
			// 
			// dtp_FaturaTarihi
			// 
			this.dtp_FaturaTarihi.Location = new System.Drawing.Point(507, 117);
			this.dtp_FaturaTarihi.Margin = new System.Windows.Forms.Padding(2);
			this.dtp_FaturaTarihi.Name = "dtp_FaturaTarihi";
			this.dtp_FaturaTarihi.Size = new System.Drawing.Size(151, 20);
			this.dtp_FaturaTarihi.TabIndex = 11;
			// 
			// btn_FaturaKes
			// 
			this.btn_FaturaKes.Location = new System.Drawing.Point(527, 161);
			this.btn_FaturaKes.Margin = new System.Windows.Forms.Padding(2);
			this.btn_FaturaKes.Name = "btn_FaturaKes";
			this.btn_FaturaKes.Size = new System.Drawing.Size(129, 35);
			this.btn_FaturaKes.TabIndex = 12;
			this.btn_FaturaKes.Text = "Fatura Kes / Kaydet";
			this.btn_FaturaKes.UseVisualStyleBackColor = true;
			this.btn_FaturaKes.Click += new System.EventHandler(this.btn_FaturaKes_Click);
			// 
			// btn_Guncelle
			// 
			this.btn_Guncelle.Location = new System.Drawing.Point(547, 213);
			this.btn_Guncelle.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Guncelle.Name = "btn_Guncelle";
			this.btn_Guncelle.Size = new System.Drawing.Size(92, 24);
			this.btn_Guncelle.TabIndex = 13;
			this.btn_Guncelle.Text = "Güncelle";
			this.btn_Guncelle.UseVisualStyleBackColor = true;
			this.btn_Guncelle.Click += new System.EventHandler(this.btn_Guncelle_Click);
			// 
			// dgv_Faturalar
			// 
			this.dgv_Faturalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Faturalar.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgv_Faturalar.Location = new System.Drawing.Point(0, 470);
			this.dgv_Faturalar.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_Faturalar.Name = "dgv_Faturalar";
			this.dgv_Faturalar.RowHeadersWidth = 51;
			this.dgv_Faturalar.RowTemplate.Height = 24;
			this.dgv_Faturalar.Size = new System.Drawing.Size(1521, 306);
			this.dgv_Faturalar.TabIndex = 14;
			this.dgv_Faturalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Faturalar_CellDoubleClick);
			// 
			// pnl_orta
			// 
			this.pnl_orta.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.pnl_orta.Controls.Add(this.txt_ToplamTutar);
			this.pnl_orta.Controls.Add(this.txt_HastaTC);
			this.pnl_orta.Controls.Add(this.label1);
			this.pnl_orta.Controls.Add(this.btn_Guncelle);
			this.pnl_orta.Controls.Add(this.lbl_OdemeDurumu);
			this.pnl_orta.Controls.Add(this.btn_HastaBilgiGetir);
			this.pnl_orta.Controls.Add(this.lbl_ToplamTutar);
			this.pnl_orta.Controls.Add(this.btn_FaturaKes);
			this.pnl_orta.Controls.Add(this.lbl_HastaTC);
			this.pnl_orta.Controls.Add(this.cmb_OdemeDurumu);
			this.pnl_orta.Controls.Add(this.dtp_FaturaTarihi);
			this.pnl_orta.Controls.Add(this.cmb_OdemeTuru);
			this.pnl_orta.Controls.Add(this.lbl_FaturaTarihi);
			this.pnl_orta.Location = new System.Drawing.Point(423, 113);
			this.pnl_orta.Name = "pnl_orta";
			this.pnl_orta.Size = new System.Drawing.Size(687, 289);
			this.pnl_orta.TabIndex = 15;
			// 
			// Frm_Fatura
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1521, 776);
			this.Controls.Add(this.pnl_orta);
			this.Controls.Add(this.dgv_Faturalar);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_Fatura";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Muhasebe ve Faturalandırma";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_Fatura_Load);
			this.Resize += new System.EventHandler(this.Frm_Fatura_Resize);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Faturalar)).EndInit();
			this.pnl_orta.ResumeLayout(false);
			this.pnl_orta.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lbl_HastaTC;
		private System.Windows.Forms.TextBox txt_HastaTC;
		private System.Windows.Forms.Button btn_HastaBilgiGetir;
		private System.Windows.Forms.Label lbl_ToplamTutar;
		private System.Windows.Forms.TextBox txt_ToplamTutar;
		private System.Windows.Forms.Label lbl_OdemeDurumu;
		private System.Windows.Forms.ComboBox cmb_OdemeDurumu;
		private System.Windows.Forms.ComboBox cmb_OdemeTuru;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lbl_FaturaTarihi;
		private System.Windows.Forms.DateTimePicker dtp_FaturaTarihi;
		private System.Windows.Forms.Button btn_FaturaKes;
		private System.Windows.Forms.Button btn_Guncelle;
		private System.Windows.Forms.DataGridView dgv_Faturalar;
		private System.Windows.Forms.Panel pnl_orta;
	}
}