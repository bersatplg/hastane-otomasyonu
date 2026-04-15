namespace HBYS_Forms_Projesi
{
	partial class Frm_Personel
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Personel));
			this.lbl_TC = new System.Windows.Forms.Label();
			this.lbl_AdSoyad = new System.Windows.Forms.Label();
			this.lbl_Gorev = new System.Windows.Forms.Label();
			this.lbl_Birim = new System.Windows.Forms.Label();
			this.lbl_Maas = new System.Windows.Forms.Label();
			this.lbl_IseGirisTarihi = new System.Windows.Forms.Label();
			this.btn_Kaydet = new System.Windows.Forms.Button();
			this.btn_Guncelle = new System.Windows.Forms.Button();
			this.btn_Sil = new System.Windows.Forms.Button();
			this.dgv_Personel = new System.Windows.Forms.DataGridView();
			this.txt_Maas = new System.Windows.Forms.TextBox();
			this.txt_TC = new System.Windows.Forms.TextBox();
			this.txt_AdSoyad = new System.Windows.Forms.TextBox();
			this.dtp_IseGirisTarihi = new System.Windows.Forms.DateTimePicker();
			this.txt_Gorev = new System.Windows.Forms.TextBox();
			this.lbl_EPosta = new System.Windows.Forms.Label();
			this.txt_EPosta = new System.Windows.Forms.TextBox();
			this.lbl_Telefon = new System.Windows.Forms.Label();
			this.txt_Telefon = new System.Windows.Forms.TextBox();
			this.pnl_orta = new System.Windows.Forms.Panel();
			this.cmb_Bolum = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Personel)).BeginInit();
			this.pnl_orta.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbl_TC
			// 
			this.lbl_TC.AutoSize = true;
			this.lbl_TC.BackColor = System.Drawing.Color.White;
			this.lbl_TC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_TC.Location = new System.Drawing.Point(42, 59);
			this.lbl_TC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_TC.Name = "lbl_TC";
			this.lbl_TC.Size = new System.Drawing.Size(108, 18);
			this.lbl_TC.TabIndex = 0;
			this.lbl_TC.Text = "T.C. Kimlik No:";
			// 
			// lbl_AdSoyad
			// 
			this.lbl_AdSoyad.AutoSize = true;
			this.lbl_AdSoyad.BackColor = System.Drawing.Color.White;
			this.lbl_AdSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_AdSoyad.Location = new System.Drawing.Point(69, 92);
			this.lbl_AdSoyad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_AdSoyad.Name = "lbl_AdSoyad";
			this.lbl_AdSoyad.Size = new System.Drawing.Size(81, 18);
			this.lbl_AdSoyad.TabIndex = 1;
			this.lbl_AdSoyad.Text = "Adı Soyadı:";
			// 
			// lbl_Gorev
			// 
			this.lbl_Gorev.AutoSize = true;
			this.lbl_Gorev.BackColor = System.Drawing.Color.White;
			this.lbl_Gorev.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Gorev.Location = new System.Drawing.Point(31, 176);
			this.lbl_Gorev.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Gorev.Name = "lbl_Gorev";
			this.lbl_Gorev.Size = new System.Drawing.Size(119, 18);
			this.lbl_Gorev.TabIndex = 2;
			this.lbl_Gorev.Text = "Görev/Pozisyon:";
			// 
			// lbl_Birim
			// 
			this.lbl_Birim.AutoSize = true;
			this.lbl_Birim.BackColor = System.Drawing.Color.White;
			this.lbl_Birim.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Birim.Location = new System.Drawing.Point(65, 207);
			this.lbl_Birim.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Birim.Name = "lbl_Birim";
			this.lbl_Birim.Size = new System.Drawing.Size(85, 18);
			this.lbl_Birim.TabIndex = 3;
			this.lbl_Birim.Text = "Birim/Klinik:";
			// 
			// lbl_Maas
			// 
			this.lbl_Maas.AutoSize = true;
			this.lbl_Maas.BackColor = System.Drawing.Color.White;
			this.lbl_Maas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Maas.Location = new System.Drawing.Point(66, 235);
			this.lbl_Maas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Maas.Name = "lbl_Maas";
			this.lbl_Maas.Size = new System.Drawing.Size(80, 18);
			this.lbl_Maas.TabIndex = 4;
			this.lbl_Maas.Text = "Maaş (TL):";
			// 
			// lbl_IseGirisTarihi
			// 
			this.lbl_IseGirisTarihi.AutoSize = true;
			this.lbl_IseGirisTarihi.BackColor = System.Drawing.Color.White;
			this.lbl_IseGirisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_IseGirisTarihi.Location = new System.Drawing.Point(38, 275);
			this.lbl_IseGirisTarihi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_IseGirisTarihi.Name = "lbl_IseGirisTarihi";
			this.lbl_IseGirisTarihi.Size = new System.Drawing.Size(106, 18);
			this.lbl_IseGirisTarihi.TabIndex = 5;
			this.lbl_IseGirisTarihi.Text = "İşe Giriş Tarihi:";
			// 
			// btn_Kaydet
			// 
			this.btn_Kaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Kaydet.ForeColor = System.Drawing.Color.Lime;
			this.btn_Kaydet.Location = new System.Drawing.Point(29, 367);
			this.btn_Kaydet.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Kaydet.Name = "btn_Kaydet";
			this.btn_Kaydet.Size = new System.Drawing.Size(88, 77);
			this.btn_Kaydet.TabIndex = 6;
			this.btn_Kaydet.Text = "Yeni Personel Kaydet";
			this.btn_Kaydet.UseVisualStyleBackColor = true;
			this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
			// 
			// btn_Guncelle
			// 
			this.btn_Guncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Guncelle.ForeColor = System.Drawing.Color.Blue;
			this.btn_Guncelle.Location = new System.Drawing.Point(121, 367);
			this.btn_Guncelle.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Guncelle.Name = "btn_Guncelle";
			this.btn_Guncelle.Size = new System.Drawing.Size(88, 77);
			this.btn_Guncelle.TabIndex = 7;
			this.btn_Guncelle.Text = "Bilgileri Güncelle";
			this.btn_Guncelle.UseVisualStyleBackColor = true;
			this.btn_Guncelle.Click += new System.EventHandler(this.btn_Guncelle_Click);
			// 
			// btn_Sil
			// 
			this.btn_Sil.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Sil.ForeColor = System.Drawing.Color.Red;
			this.btn_Sil.Location = new System.Drawing.Point(209, 367);
			this.btn_Sil.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Sil.Name = "btn_Sil";
			this.btn_Sil.Size = new System.Drawing.Size(93, 77);
			this.btn_Sil.TabIndex = 8;
			this.btn_Sil.Text = "Personeli Sil";
			this.btn_Sil.UseVisualStyleBackColor = true;
			this.btn_Sil.Click += new System.EventHandler(this.btn_Sil_Click);
			// 
			// dgv_Personel
			// 
			this.dgv_Personel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Personel.Location = new System.Drawing.Point(391, 35);
			this.dgv_Personel.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_Personel.Name = "dgv_Personel";
			this.dgv_Personel.RowHeadersWidth = 51;
			this.dgv_Personel.RowTemplate.Height = 24;
			this.dgv_Personel.Size = new System.Drawing.Size(1032, 283);
			this.dgv_Personel.TabIndex = 9;
			this.dgv_Personel.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Personel_CellDoubleClick);
			// 
			// txt_Maas
			// 
			this.txt_Maas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Maas.Location = new System.Drawing.Point(189, 232);
			this.txt_Maas.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Maas.Name = "txt_Maas";
			this.txt_Maas.Size = new System.Drawing.Size(125, 24);
			this.txt_Maas.TabIndex = 10;
			// 
			// txt_TC
			// 
			this.txt_TC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_TC.Location = new System.Drawing.Point(189, 56);
			this.txt_TC.Margin = new System.Windows.Forms.Padding(2);
			this.txt_TC.Name = "txt_TC";
			this.txt_TC.Size = new System.Drawing.Size(125, 24);
			this.txt_TC.TabIndex = 11;
			// 
			// txt_AdSoyad
			// 
			this.txt_AdSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_AdSoyad.Location = new System.Drawing.Point(189, 92);
			this.txt_AdSoyad.Margin = new System.Windows.Forms.Padding(2);
			this.txt_AdSoyad.Name = "txt_AdSoyad";
			this.txt_AdSoyad.Size = new System.Drawing.Size(125, 24);
			this.txt_AdSoyad.TabIndex = 12;
			// 
			// dtp_IseGirisTarihi
			// 
			this.dtp_IseGirisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.dtp_IseGirisTarihi.Location = new System.Drawing.Point(163, 270);
			this.dtp_IseGirisTarihi.Margin = new System.Windows.Forms.Padding(2);
			this.dtp_IseGirisTarihi.Name = "dtp_IseGirisTarihi";
			this.dtp_IseGirisTarihi.Size = new System.Drawing.Size(224, 24);
			this.dtp_IseGirisTarihi.TabIndex = 13;
			// 
			// txt_Gorev
			// 
			this.txt_Gorev.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Gorev.Location = new System.Drawing.Point(189, 176);
			this.txt_Gorev.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Gorev.Name = "txt_Gorev";
			this.txt_Gorev.Size = new System.Drawing.Size(125, 24);
			this.txt_Gorev.TabIndex = 14;
			// 
			// lbl_EPosta
			// 
			this.lbl_EPosta.AutoSize = true;
			this.lbl_EPosta.BackColor = System.Drawing.Color.White;
			this.lbl_EPosta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_EPosta.Location = new System.Drawing.Point(84, 126);
			this.lbl_EPosta.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_EPosta.Name = "lbl_EPosta";
			this.lbl_EPosta.Size = new System.Drawing.Size(66, 18);
			this.lbl_EPosta.TabIndex = 16;
			this.lbl_EPosta.Text = "E-Posta:";
			// 
			// txt_EPosta
			// 
			this.txt_EPosta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_EPosta.Location = new System.Drawing.Point(189, 120);
			this.txt_EPosta.Margin = new System.Windows.Forms.Padding(2);
			this.txt_EPosta.Name = "txt_EPosta";
			this.txt_EPosta.Size = new System.Drawing.Size(125, 24);
			this.txt_EPosta.TabIndex = 17;
			// 
			// lbl_Telefon
			// 
			this.lbl_Telefon.AutoSize = true;
			this.lbl_Telefon.BackColor = System.Drawing.Color.White;
			this.lbl_Telefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Telefon.Location = new System.Drawing.Point(89, 154);
			this.lbl_Telefon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Telefon.Name = "lbl_Telefon";
			this.lbl_Telefon.Size = new System.Drawing.Size(61, 18);
			this.lbl_Telefon.TabIndex = 18;
			this.lbl_Telefon.Text = "Telefon:";
			// 
			// txt_Telefon
			// 
			this.txt_Telefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Telefon.Location = new System.Drawing.Point(189, 148);
			this.txt_Telefon.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Telefon.Name = "txt_Telefon";
			this.txt_Telefon.Size = new System.Drawing.Size(125, 24);
			this.txt_Telefon.TabIndex = 19;
			// 
			// pnl_orta
			// 
			this.pnl_orta.BackColor = System.Drawing.Color.Transparent;
			this.pnl_orta.Controls.Add(this.cmb_Bolum);
			this.pnl_orta.Controls.Add(this.lbl_TC);
			this.pnl_orta.Controls.Add(this.lbl_Telefon);
			this.pnl_orta.Controls.Add(this.txt_Telefon);
			this.pnl_orta.Controls.Add(this.lbl_EPosta);
			this.pnl_orta.Controls.Add(this.lbl_Gorev);
			this.pnl_orta.Controls.Add(this.lbl_Maas);
			this.pnl_orta.Controls.Add(this.lbl_IseGirisTarihi);
			this.pnl_orta.Controls.Add(this.lbl_Birim);
			this.pnl_orta.Controls.Add(this.txt_EPosta);
			this.pnl_orta.Controls.Add(this.lbl_AdSoyad);
			this.pnl_orta.Controls.Add(this.btn_Kaydet);
			this.pnl_orta.Controls.Add(this.btn_Guncelle);
			this.pnl_orta.Controls.Add(this.btn_Sil);
			this.pnl_orta.Controls.Add(this.txt_Gorev);
			this.pnl_orta.Controls.Add(this.dgv_Personel);
			this.pnl_orta.Controls.Add(this.dtp_IseGirisTarihi);
			this.pnl_orta.Controls.Add(this.txt_Maas);
			this.pnl_orta.Controls.Add(this.txt_AdSoyad);
			this.pnl_orta.Controls.Add(this.txt_TC);
			this.pnl_orta.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnl_orta.Location = new System.Drawing.Point(0, 0);
			this.pnl_orta.Name = "pnl_orta";
			this.pnl_orta.Size = new System.Drawing.Size(1544, 642);
			this.pnl_orta.TabIndex = 20;
			// 
			// cmb_Bolum
			// 
			this.cmb_Bolum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmb_Bolum.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.cmb_Bolum.FormattingEnabled = true;
			this.cmb_Bolum.Location = new System.Drawing.Point(189, 204);
			this.cmb_Bolum.Name = "cmb_Bolum";
			this.cmb_Bolum.Size = new System.Drawing.Size(121, 26);
			this.cmb_Bolum.TabIndex = 20;
			// 
			// Frm_Personel
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1544, 642);
			this.Controls.Add(this.pnl_orta);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_Personel";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Personel";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_Personel_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Personel)).EndInit();
			this.pnl_orta.ResumeLayout(false);
			this.pnl_orta.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lbl_TC;
		private System.Windows.Forms.Label lbl_AdSoyad;
		private System.Windows.Forms.Label lbl_Gorev;
		private System.Windows.Forms.Label lbl_Birim;
		private System.Windows.Forms.Label lbl_Maas;
		private System.Windows.Forms.Label lbl_IseGirisTarihi;
		private System.Windows.Forms.Button btn_Kaydet;
		private System.Windows.Forms.Button btn_Guncelle;
		private System.Windows.Forms.Button btn_Sil;
		private System.Windows.Forms.DataGridView dgv_Personel;
		private System.Windows.Forms.TextBox txt_Maas;
		private System.Windows.Forms.TextBox txt_TC;
		private System.Windows.Forms.TextBox txt_AdSoyad;
		private System.Windows.Forms.DateTimePicker dtp_IseGirisTarihi;
		private System.Windows.Forms.TextBox txt_Gorev;
		private System.Windows.Forms.Label lbl_EPosta;
		private System.Windows.Forms.TextBox txt_EPosta;
		private System.Windows.Forms.Label lbl_Telefon;
		private System.Windows.Forms.TextBox txt_Telefon;
		private System.Windows.Forms.Panel pnl_orta;
		private System.Windows.Forms.ComboBox cmb_Bolum;
	}
}