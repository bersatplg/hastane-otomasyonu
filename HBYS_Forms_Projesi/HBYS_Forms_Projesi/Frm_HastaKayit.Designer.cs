using System.Windows.Forms;

namespace HBYS_Forms_Projesi
{
	partial class Frm_HastaKayit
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_HastaKayit));
			this.lbl_TC = new System.Windows.Forms.Label();
			this.lbl_Ad = new System.Windows.Forms.Label();
			this.lbl_Soyad = new System.Windows.Forms.Label();
			this.lbl_DogumTarihi = new System.Windows.Forms.Label();
			this.lbl_Cinsiyet = new System.Windows.Forms.Label();
			this.lbl_Telefon = new System.Windows.Forms.Label();
			this.lbl_Adres = new System.Windows.Forms.Label();
			this.txt_TC = new System.Windows.Forms.TextBox();
			this.txt_Ad = new System.Windows.Forms.TextBox();
			this.txt_Soyad = new System.Windows.Forms.TextBox();
			this.txt_Telefon = new System.Windows.Forms.TextBox();
			this.txt_Adres = new System.Windows.Forms.TextBox();
			this.dtp_DogumTarihi = new System.Windows.Forms.DateTimePicker();
			this.btn_Kaydet = new System.Windows.Forms.Button();
			this.btn_Guncelle = new System.Windows.Forms.Button();
			this.btn_Sil = new System.Windows.Forms.Button();
			this.dgv_Hastalar = new System.Windows.Forms.DataGridView();
			this.gb_Cinsiyet = new System.Windows.Forms.GroupBox();
			this.rb_Erkek = new System.Windows.Forms.RadioButton();
			this.rb_Kadin = new System.Windows.Forms.RadioButton();
			this.pnl_orta = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Hastalar)).BeginInit();
			this.gb_Cinsiyet.SuspendLayout();
			this.pnl_orta.SuspendLayout();
			this.SuspendLayout();
			// 
			// lbl_TC
			// 
			this.lbl_TC.AutoSize = true;
			this.lbl_TC.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_TC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_TC.Location = new System.Drawing.Point(90, 20);
			this.lbl_TC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_TC.Name = "lbl_TC";
			this.lbl_TC.Size = new System.Drawing.Size(124, 20);
			this.lbl_TC.TabIndex = 0;
			this.lbl_TC.Text = "T.C. Kimlik No:";
			// 
			// lbl_Ad
			// 
			this.lbl_Ad.AutoSize = true;
			this.lbl_Ad.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_Ad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Ad.Location = new System.Drawing.Point(104, 53);
			this.lbl_Ad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Ad.Name = "lbl_Ad";
			this.lbl_Ad.Size = new System.Drawing.Size(40, 20);
			this.lbl_Ad.TabIndex = 1;
			this.lbl_Ad.Text = "Adı:";
			// 
			// lbl_Soyad
			// 
			this.lbl_Soyad.AutoSize = true;
			this.lbl_Soyad.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_Soyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Soyad.Location = new System.Drawing.Point(103, 83);
			this.lbl_Soyad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Soyad.Name = "lbl_Soyad";
			this.lbl_Soyad.Size = new System.Drawing.Size(68, 20);
			this.lbl_Soyad.TabIndex = 2;
			this.lbl_Soyad.Text = "Soyadı:";
			// 
			// lbl_DogumTarihi
			// 
			this.lbl_DogumTarihi.AutoSize = true;
			this.lbl_DogumTarihi.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_DogumTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_DogumTarihi.Location = new System.Drawing.Point(92, 118);
			this.lbl_DogumTarihi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_DogumTarihi.Name = "lbl_DogumTarihi";
			this.lbl_DogumTarihi.Size = new System.Drawing.Size(120, 20);
			this.lbl_DogumTarihi.TabIndex = 3;
			this.lbl_DogumTarihi.Text = "Doğum Tarihi:";
			// 
			// lbl_Cinsiyet
			// 
			this.lbl_Cinsiyet.AutoSize = true;
			this.lbl_Cinsiyet.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_Cinsiyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Cinsiyet.Location = new System.Drawing.Point(91, 160);
			this.lbl_Cinsiyet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Cinsiyet.Name = "lbl_Cinsiyet";
			this.lbl_Cinsiyet.Size = new System.Drawing.Size(77, 20);
			this.lbl_Cinsiyet.TabIndex = 4;
			this.lbl_Cinsiyet.Text = "Cinsiyet:";
			// 
			// lbl_Telefon
			// 
			this.lbl_Telefon.AutoSize = true;
			this.lbl_Telefon.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_Telefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Telefon.Location = new System.Drawing.Point(98, 189);
			this.lbl_Telefon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Telefon.Name = "lbl_Telefon";
			this.lbl_Telefon.Size = new System.Drawing.Size(74, 20);
			this.lbl_Telefon.TabIndex = 5;
			this.lbl_Telefon.Text = "Telefon:";
			// 
			// lbl_Adres
			// 
			this.lbl_Adres.AutoSize = true;
			this.lbl_Adres.BackColor = System.Drawing.Color.WhiteSmoke;
			this.lbl_Adres.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Adres.Location = new System.Drawing.Point(104, 219);
			this.lbl_Adres.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Adres.Name = "lbl_Adres";
			this.lbl_Adres.Size = new System.Drawing.Size(61, 20);
			this.lbl_Adres.TabIndex = 6;
			this.lbl_Adres.Text = "Adres:";
			// 
			// txt_TC
			// 
			this.txt_TC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_TC.Location = new System.Drawing.Point(218, 17);
			this.txt_TC.Margin = new System.Windows.Forms.Padding(2);
			this.txt_TC.Name = "txt_TC";
			this.txt_TC.Size = new System.Drawing.Size(150, 26);
			this.txt_TC.TabIndex = 7;
			// 
			// txt_Ad
			// 
			this.txt_Ad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Ad.Location = new System.Drawing.Point(218, 47);
			this.txt_Ad.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Ad.Name = "txt_Ad";
			this.txt_Ad.Size = new System.Drawing.Size(150, 26);
			this.txt_Ad.TabIndex = 8;
			// 
			// txt_Soyad
			// 
			this.txt_Soyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Soyad.Location = new System.Drawing.Point(218, 77);
			this.txt_Soyad.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Soyad.Name = "txt_Soyad";
			this.txt_Soyad.Size = new System.Drawing.Size(150, 26);
			this.txt_Soyad.TabIndex = 9;
			// 
			// txt_Telefon
			// 
			this.txt_Telefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Telefon.Location = new System.Drawing.Point(220, 184);
			this.txt_Telefon.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Telefon.Name = "txt_Telefon";
			this.txt_Telefon.Size = new System.Drawing.Size(148, 26);
			this.txt_Telefon.TabIndex = 10;
			// 
			// txt_Adres
			// 
			this.txt_Adres.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txt_Adres.Location = new System.Drawing.Point(218, 216);
			this.txt_Adres.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Adres.Name = "txt_Adres";
			this.txt_Adres.Size = new System.Drawing.Size(150, 26);
			this.txt_Adres.TabIndex = 11;
			// 
			// dtp_DogumTarihi
			// 
			this.dtp_DogumTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.dtp_DogumTarihi.Location = new System.Drawing.Point(220, 120);
			this.dtp_DogumTarihi.Margin = new System.Windows.Forms.Padding(2);
			this.dtp_DogumTarihi.Name = "dtp_DogumTarihi";
			this.dtp_DogumTarihi.Size = new System.Drawing.Size(233, 26);
			this.dtp_DogumTarihi.TabIndex = 12;
			// 
			// btn_Kaydet
			// 
			this.btn_Kaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Kaydet.ForeColor = System.Drawing.Color.Lime;
			this.btn_Kaydet.Location = new System.Drawing.Point(85, 267);
			this.btn_Kaydet.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Kaydet.Name = "btn_Kaydet";
			this.btn_Kaydet.Size = new System.Drawing.Size(103, 51);
			this.btn_Kaydet.TabIndex = 14;
			this.btn_Kaydet.Text = "Yeni Hasta Kaydet";
			this.btn_Kaydet.UseVisualStyleBackColor = true;
			this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
			// 
			// btn_Guncelle
			// 
			this.btn_Guncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Guncelle.ForeColor = System.Drawing.Color.Blue;
			this.btn_Guncelle.Location = new System.Drawing.Point(206, 269);
			this.btn_Guncelle.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Guncelle.Name = "btn_Guncelle";
			this.btn_Guncelle.Size = new System.Drawing.Size(107, 51);
			this.btn_Guncelle.TabIndex = 15;
			this.btn_Guncelle.Text = "Kaydı Güncelle";
			this.btn_Guncelle.UseVisualStyleBackColor = true;
			this.btn_Guncelle.Click += new System.EventHandler(this.btn_Guncelle_Click);
			// 
			// btn_Sil
			// 
			this.btn_Sil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Sil.ForeColor = System.Drawing.Color.Red;
			this.btn_Sil.Location = new System.Drawing.Point(317, 269);
			this.btn_Sil.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Sil.Name = "btn_Sil";
			this.btn_Sil.Size = new System.Drawing.Size(98, 51);
			this.btn_Sil.TabIndex = 16;
			this.btn_Sil.Text = "Kaydı Sil";
			this.btn_Sil.UseVisualStyleBackColor = true;
			this.btn_Sil.Click += new System.EventHandler(this.btn_Sil_Click);
			// 
			// dgv_Hastalar
			// 
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
			this.dgv_Hastalar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.dgv_Hastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Hastalar.Location = new System.Drawing.Point(467, 2);
			this.dgv_Hastalar.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_Hastalar.Name = "dgv_Hastalar";
			this.dgv_Hastalar.RowHeadersWidth = 51;
			this.dgv_Hastalar.RowTemplate.Height = 24;
			this.dgv_Hastalar.Size = new System.Drawing.Size(859, 433);
			this.dgv_Hastalar.TabIndex = 17;
			this.dgv_Hastalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Hastalar_CellDoubleClick);
			this.dgv_Hastalar.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv_Hastalar_DataBindingComplete);
			// 
			// gb_Cinsiyet
			// 
			this.gb_Cinsiyet.Controls.Add(this.rb_Erkek);
			this.gb_Cinsiyet.Controls.Add(this.rb_Kadin);
			this.gb_Cinsiyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.gb_Cinsiyet.Location = new System.Drawing.Point(218, 145);
			this.gb_Cinsiyet.Margin = new System.Windows.Forms.Padding(2);
			this.gb_Cinsiyet.Name = "gb_Cinsiyet";
			this.gb_Cinsiyet.Padding = new System.Windows.Forms.Padding(2);
			this.gb_Cinsiyet.Size = new System.Drawing.Size(191, 35);
			this.gb_Cinsiyet.TabIndex = 18;
			this.gb_Cinsiyet.TabStop = false;
			// 
			// rb_Erkek
			// 
			this.rb_Erkek.AutoSize = true;
			this.rb_Erkek.Location = new System.Drawing.Point(108, 15);
			this.rb_Erkek.Margin = new System.Windows.Forms.Padding(2);
			this.rb_Erkek.Name = "rb_Erkek";
			this.rb_Erkek.Size = new System.Drawing.Size(73, 24);
			this.rb_Erkek.TabIndex = 1;
			this.rb_Erkek.TabStop = true;
			this.rb_Erkek.Text = "Erkek";
			this.rb_Erkek.UseVisualStyleBackColor = true;
			// 
			// rb_Kadin
			// 
			this.rb_Kadin.AutoSize = true;
			this.rb_Kadin.Location = new System.Drawing.Point(2, 15);
			this.rb_Kadin.Margin = new System.Windows.Forms.Padding(2);
			this.rb_Kadin.Name = "rb_Kadin";
			this.rb_Kadin.Size = new System.Drawing.Size(72, 24);
			this.rb_Kadin.TabIndex = 0;
			this.rb_Kadin.TabStop = true;
			this.rb_Kadin.Text = "Kadın";
			this.rb_Kadin.UseVisualStyleBackColor = true;
			// 
			// pnl_orta
			// 
			this.pnl_orta.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.pnl_orta.Controls.Add(this.txt_Ad);
			this.pnl_orta.Controls.Add(this.btn_Kaydet);
			this.pnl_orta.Controls.Add(this.gb_Cinsiyet);
			this.pnl_orta.Controls.Add(this.lbl_Adres);
			this.pnl_orta.Controls.Add(this.txt_TC);
			this.pnl_orta.Controls.Add(this.lbl_Telefon);
			this.pnl_orta.Controls.Add(this.dgv_Hastalar);
			this.pnl_orta.Controls.Add(this.lbl_Cinsiyet);
			this.pnl_orta.Controls.Add(this.txt_Soyad);
			this.pnl_orta.Controls.Add(this.lbl_DogumTarihi);
			this.pnl_orta.Controls.Add(this.btn_Sil);
			this.pnl_orta.Controls.Add(this.lbl_Soyad);
			this.pnl_orta.Controls.Add(this.txt_Telefon);
			this.pnl_orta.Controls.Add(this.lbl_Ad);
			this.pnl_orta.Controls.Add(this.btn_Guncelle);
			this.pnl_orta.Controls.Add(this.lbl_TC);
			this.pnl_orta.Controls.Add(this.txt_Adres);
			this.pnl_orta.Controls.Add(this.dtp_DogumTarihi);
			this.pnl_orta.Location = new System.Drawing.Point(199, 30);
			this.pnl_orta.Name = "pnl_orta";
			this.pnl_orta.Size = new System.Drawing.Size(1372, 561);
			this.pnl_orta.TabIndex = 19;
			// 
			// Frm_HastaKayit
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1733, 901);
			this.Controls.Add(this.pnl_orta);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_HastaKayit";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hasta Kayıt";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_HastaKayit_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Hastalar)).EndInit();
			this.gb_Cinsiyet.ResumeLayout(false);
			this.gb_Cinsiyet.PerformLayout();
			this.pnl_orta.ResumeLayout(false);
			this.pnl_orta.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lbl_TC;
		private System.Windows.Forms.Label lbl_Ad;
		private System.Windows.Forms.Label lbl_Soyad;
		private System.Windows.Forms.Label lbl_DogumTarihi;
		private System.Windows.Forms.Label lbl_Cinsiyet;
		private System.Windows.Forms.Label lbl_Telefon;
		private System.Windows.Forms.Label lbl_Adres;
		private System.Windows.Forms.TextBox txt_TC;
		private System.Windows.Forms.TextBox txt_Ad;
		private System.Windows.Forms.TextBox txt_Soyad;
		private System.Windows.Forms.TextBox txt_Telefon;
		private System.Windows.Forms.TextBox txt_Adres;
		private System.Windows.Forms.DateTimePicker dtp_DogumTarihi;
		private System.Windows.Forms.Button btn_Kaydet;
		private System.Windows.Forms.Button btn_Guncelle;
		private System.Windows.Forms.Button btn_Sil;
		private System.Windows.Forms.DataGridView dgv_Hastalar;
		private GroupBox gb_Cinsiyet;
		private RadioButton rb_Erkek;
		private RadioButton rb_Kadin;
		private Panel pnl_orta;
	}
}