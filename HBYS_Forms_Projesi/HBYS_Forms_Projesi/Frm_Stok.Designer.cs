namespace HBYS_Forms_Projesi
{
	partial class Frm_Stok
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Stok));
			this.txt_UrunAdi = new System.Windows.Forms.TextBox();
			this.txt_BirimFiyat = new System.Windows.Forms.TextBox();
			this.txt_Miktar = new System.Windows.Forms.TextBox();
			this.txt_Birim = new System.Windows.Forms.TextBox();
			this.lbl_UrunAdi = new System.Windows.Forms.Label();
			this.lbl_Kategori = new System.Windows.Forms.Label();
			this.cmb_Kategori = new System.Windows.Forms.ComboBox();
			this.lbl_Miktar = new System.Windows.Forms.Label();
			this.lbl_Birim = new System.Windows.Forms.Label();
			this.lbl_BirimFiyat = new System.Windows.Forms.Label();
			this.lbl_Tedarikci = new System.Windows.Forms.Label();
			this.txt_Tedarikci = new System.Windows.Forms.TextBox();
			this.btn_Kaydet = new System.Windows.Forms.Button();
			this.btn_Guncelle = new System.Windows.Forms.Button();
			this.btn_Sil = new System.Windows.Forms.Button();
			this.dgv_Stok = new System.Windows.Forms.DataGridView();
			this.pnl_orta = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Stok)).BeginInit();
			this.pnl_orta.SuspendLayout();
			this.SuspendLayout();
			// 
			// txt_UrunAdi
			// 
			this.txt_UrunAdi.Location = new System.Drawing.Point(206, 66);
			this.txt_UrunAdi.Margin = new System.Windows.Forms.Padding(2);
			this.txt_UrunAdi.Name = "txt_UrunAdi";
			this.txt_UrunAdi.Size = new System.Drawing.Size(129, 20);
			this.txt_UrunAdi.TabIndex = 0;
			// 
			// txt_BirimFiyat
			// 
			this.txt_BirimFiyat.Location = new System.Drawing.Point(207, 194);
			this.txt_BirimFiyat.Margin = new System.Windows.Forms.Padding(2);
			this.txt_BirimFiyat.Name = "txt_BirimFiyat";
			this.txt_BirimFiyat.Size = new System.Drawing.Size(129, 20);
			this.txt_BirimFiyat.TabIndex = 1;
			// 
			// txt_Miktar
			// 
			this.txt_Miktar.Location = new System.Drawing.Point(206, 126);
			this.txt_Miktar.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Miktar.Name = "txt_Miktar";
			this.txt_Miktar.Size = new System.Drawing.Size(129, 20);
			this.txt_Miktar.TabIndex = 2;
			// 
			// txt_Birim
			// 
			this.txt_Birim.Location = new System.Drawing.Point(206, 157);
			this.txt_Birim.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Birim.Name = "txt_Birim";
			this.txt_Birim.Size = new System.Drawing.Size(129, 20);
			this.txt_Birim.TabIndex = 3;
			// 
			// lbl_UrunAdi
			// 
			this.lbl_UrunAdi.AutoSize = true;
			this.lbl_UrunAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_UrunAdi.Location = new System.Drawing.Point(102, 69);
			this.lbl_UrunAdi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_UrunAdi.Name = "lbl_UrunAdi";
			this.lbl_UrunAdi.Size = new System.Drawing.Size(84, 20);
			this.lbl_UrunAdi.TabIndex = 4;
			this.lbl_UrunAdi.Text = "Ürün Adı:";
			// 
			// lbl_Kategori
			// 
			this.lbl_Kategori.AutoSize = true;
			this.lbl_Kategori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Kategori.Location = new System.Drawing.Point(103, 99);
			this.lbl_Kategori.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Kategori.Name = "lbl_Kategori";
			this.lbl_Kategori.Size = new System.Drawing.Size(81, 20);
			this.lbl_Kategori.TabIndex = 5;
			this.lbl_Kategori.Text = "Kategori:";
			// 
			// cmb_Kategori
			// 
			this.cmb_Kategori.FormattingEnabled = true;
			this.cmb_Kategori.Location = new System.Drawing.Point(206, 99);
			this.cmb_Kategori.Margin = new System.Windows.Forms.Padding(2);
			this.cmb_Kategori.Name = "cmb_Kategori";
			this.cmb_Kategori.Size = new System.Drawing.Size(129, 21);
			this.cmb_Kategori.TabIndex = 6;
			// 
			// lbl_Miktar
			// 
			this.lbl_Miktar.AutoSize = true;
			this.lbl_Miktar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Miktar.Location = new System.Drawing.Point(115, 131);
			this.lbl_Miktar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Miktar.Name = "lbl_Miktar";
			this.lbl_Miktar.Size = new System.Drawing.Size(58, 20);
			this.lbl_Miktar.TabIndex = 7;
			this.lbl_Miktar.Text = "Miktar";
			// 
			// lbl_Birim
			// 
			this.lbl_Birim.AutoSize = true;
			this.lbl_Birim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Birim.Location = new System.Drawing.Point(114, 162);
			this.lbl_Birim.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Birim.Name = "lbl_Birim";
			this.lbl_Birim.Size = new System.Drawing.Size(49, 20);
			this.lbl_Birim.TabIndex = 8;
			this.lbl_Birim.Text = "Birim";
			// 
			// lbl_BirimFiyat
			// 
			this.lbl_BirimFiyat.AutoSize = true;
			this.lbl_BirimFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_BirimFiyat.Location = new System.Drawing.Point(103, 196);
			this.lbl_BirimFiyat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_BirimFiyat.Name = "lbl_BirimFiyat";
			this.lbl_BirimFiyat.Size = new System.Drawing.Size(93, 20);
			this.lbl_BirimFiyat.TabIndex = 9;
			this.lbl_BirimFiyat.Text = "Birim Fiyat";
			// 
			// lbl_Tedarikci
			// 
			this.lbl_Tedarikci.AutoSize = true;
			this.lbl_Tedarikci.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Tedarikci.Location = new System.Drawing.Point(107, 233);
			this.lbl_Tedarikci.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Tedarikci.Name = "lbl_Tedarikci";
			this.lbl_Tedarikci.Size = new System.Drawing.Size(81, 20);
			this.lbl_Tedarikci.TabIndex = 10;
			this.lbl_Tedarikci.Text = "Tedarikçi";
			// 
			// txt_Tedarikci
			// 
			this.txt_Tedarikci.Location = new System.Drawing.Point(206, 233);
			this.txt_Tedarikci.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Tedarikci.Name = "txt_Tedarikci";
			this.txt_Tedarikci.Size = new System.Drawing.Size(129, 20);
			this.txt_Tedarikci.TabIndex = 11;
			// 
			// btn_Kaydet
			// 
			this.btn_Kaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Kaydet.ForeColor = System.Drawing.Color.Lime;
			this.btn_Kaydet.Location = new System.Drawing.Point(76, 271);
			this.btn_Kaydet.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Kaydet.Name = "btn_Kaydet";
			this.btn_Kaydet.Size = new System.Drawing.Size(97, 96);
			this.btn_Kaydet.TabIndex = 12;
			this.btn_Kaydet.Text = "Yeni Ürün Ekle";
			this.btn_Kaydet.UseVisualStyleBackColor = true;
			this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
			// 
			// btn_Guncelle
			// 
			this.btn_Guncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Guncelle.ForeColor = System.Drawing.Color.Blue;
			this.btn_Guncelle.Location = new System.Drawing.Point(278, 271);
			this.btn_Guncelle.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Guncelle.Name = "btn_Guncelle";
			this.btn_Guncelle.Size = new System.Drawing.Size(97, 96);
			this.btn_Guncelle.TabIndex = 13;
			this.btn_Guncelle.Text = "Ürün Güncelle";
			this.btn_Guncelle.UseVisualStyleBackColor = true;
			this.btn_Guncelle.Click += new System.EventHandler(this.btn_Guncelle_Click);
			// 
			// btn_Sil
			// 
			this.btn_Sil.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Sil.ForeColor = System.Drawing.Color.Red;
			this.btn_Sil.Location = new System.Drawing.Point(177, 271);
			this.btn_Sil.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Sil.Name = "btn_Sil";
			this.btn_Sil.Size = new System.Drawing.Size(97, 96);
			this.btn_Sil.TabIndex = 14;
			this.btn_Sil.Text = "Ürünü Sil";
			this.btn_Sil.UseVisualStyleBackColor = true;
			this.btn_Sil.Click += new System.EventHandler(this.btn_Sil_Click);
			// 
			// dgv_Stok
			// 
			this.dgv_Stok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Stok.Location = new System.Drawing.Point(501, 54);
			this.dgv_Stok.Margin = new System.Windows.Forms.Padding(2);
			this.dgv_Stok.Name = "dgv_Stok";
			this.dgv_Stok.RowHeadersWidth = 51;
			this.dgv_Stok.RowTemplate.Height = 24;
			this.dgv_Stok.Size = new System.Drawing.Size(780, 481);
			this.dgv_Stok.TabIndex = 15;
			this.dgv_Stok.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Stok_CellDoubleClick);
			// 
			// pnl_orta
			// 
			this.pnl_orta.BackColor = System.Drawing.Color.Transparent;
			this.pnl_orta.Controls.Add(this.dgv_Stok);
			this.pnl_orta.Controls.Add(this.txt_UrunAdi);
			this.pnl_orta.Controls.Add(this.btn_Sil);
			this.pnl_orta.Controls.Add(this.txt_BirimFiyat);
			this.pnl_orta.Controls.Add(this.btn_Guncelle);
			this.pnl_orta.Controls.Add(this.txt_Miktar);
			this.pnl_orta.Controls.Add(this.btn_Kaydet);
			this.pnl_orta.Controls.Add(this.txt_Birim);
			this.pnl_orta.Controls.Add(this.txt_Tedarikci);
			this.pnl_orta.Controls.Add(this.lbl_UrunAdi);
			this.pnl_orta.Controls.Add(this.lbl_Tedarikci);
			this.pnl_orta.Controls.Add(this.lbl_Kategori);
			this.pnl_orta.Controls.Add(this.lbl_BirimFiyat);
			this.pnl_orta.Controls.Add(this.cmb_Kategori);
			this.pnl_orta.Controls.Add(this.lbl_Birim);
			this.pnl_orta.Controls.Add(this.lbl_Miktar);
			this.pnl_orta.Location = new System.Drawing.Point(8, 12);
			this.pnl_orta.Name = "pnl_orta";
			this.pnl_orta.Size = new System.Drawing.Size(1384, 645);
			this.pnl_orta.TabIndex = 16;
			// 
			// Frm_Stok
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1519, 658);
			this.Controls.Add(this.pnl_orta);
			this.DoubleBuffered = true;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_Stok";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Stok ve Envanter Yönetimi";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_Stok_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Stok)).EndInit();
			this.pnl_orta.ResumeLayout(false);
			this.pnl_orta.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TextBox txt_UrunAdi;
		private System.Windows.Forms.TextBox txt_BirimFiyat;
		private System.Windows.Forms.TextBox txt_Miktar;
		private System.Windows.Forms.TextBox txt_Birim;
		private System.Windows.Forms.Label lbl_UrunAdi;
		private System.Windows.Forms.Label lbl_Kategori;
		private System.Windows.Forms.ComboBox cmb_Kategori;
		private System.Windows.Forms.Label lbl_Miktar;
		private System.Windows.Forms.Label lbl_Birim;
		private System.Windows.Forms.Label lbl_BirimFiyat;
		private System.Windows.Forms.Label lbl_Tedarikci;
		private System.Windows.Forms.TextBox txt_Tedarikci;
		private System.Windows.Forms.Button btn_Kaydet;
		private System.Windows.Forms.Button btn_Guncelle;
		private System.Windows.Forms.Button btn_Sil;
		private System.Windows.Forms.DataGridView dgv_Stok;
		private System.Windows.Forms.Panel pnl_orta;
	}
}