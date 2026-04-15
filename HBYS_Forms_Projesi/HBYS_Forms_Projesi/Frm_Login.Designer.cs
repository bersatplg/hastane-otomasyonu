namespace HBYS_Forms_Projesi
{
	partial class Frm_Login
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Login));
			this.lbl_Sifre = new System.Windows.Forms.Label();
			this.lbl_KullaniciAdi = new System.Windows.Forms.Label();
			this.txt_Sifre = new System.Windows.Forms.TextBox();
			this.txt_KullaniciAdi = new System.Windows.Forms.TextBox();
			this.btn_Giris = new System.Windows.Forms.Button();
			this.btn_Cikis = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbl_Sifre
			// 
			this.lbl_Sifre.AutoSize = true;
			this.lbl_Sifre.BackColor = System.Drawing.Color.White;
			this.lbl_Sifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_Sifre.Location = new System.Drawing.Point(25, 171);
			this.lbl_Sifre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_Sifre.Name = "lbl_Sifre";
			this.lbl_Sifre.Size = new System.Drawing.Size(45, 17);
			this.lbl_Sifre.TabIndex = 0;
			this.lbl_Sifre.Text = "Şifre :";
			// 
			// lbl_KullaniciAdi
			// 
			this.lbl_KullaniciAdi.AutoSize = true;
			this.lbl_KullaniciAdi.BackColor = System.Drawing.Color.White;
			this.lbl_KullaniciAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lbl_KullaniciAdi.Location = new System.Drawing.Point(25, 148);
			this.lbl_KullaniciAdi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lbl_KullaniciAdi.Name = "lbl_KullaniciAdi";
			this.lbl_KullaniciAdi.Size = new System.Drawing.Size(92, 17);
			this.lbl_KullaniciAdi.TabIndex = 1;
			this.lbl_KullaniciAdi.Text = "Kullanıcı Adı :";
			// 
			// txt_Sifre
			// 
			this.txt_Sifre.Location = new System.Drawing.Point(121, 168);
			this.txt_Sifre.Margin = new System.Windows.Forms.Padding(2);
			this.txt_Sifre.Name = "txt_Sifre";
			this.txt_Sifre.PasswordChar = '*';
			this.txt_Sifre.Size = new System.Drawing.Size(86, 20);
			this.txt_Sifre.TabIndex = 2;
			// 
			// txt_KullaniciAdi
			// 
			this.txt_KullaniciAdi.Location = new System.Drawing.Point(121, 147);
			this.txt_KullaniciAdi.Margin = new System.Windows.Forms.Padding(2);
			this.txt_KullaniciAdi.Name = "txt_KullaniciAdi";
			this.txt_KullaniciAdi.Size = new System.Drawing.Size(86, 20);
			this.txt_KullaniciAdi.TabIndex = 1;
			// 
			// btn_Giris
			// 
			this.btn_Giris.BackColor = System.Drawing.Color.White;
			this.btn_Giris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_Giris.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Giris.ForeColor = System.Drawing.Color.Lime;
			this.btn_Giris.Location = new System.Drawing.Point(75, 195);
			this.btn_Giris.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Giris.Name = "btn_Giris";
			this.btn_Giris.Size = new System.Drawing.Size(55, 32);
			this.btn_Giris.TabIndex = 3;
			this.btn_Giris.Text = "Giriş Yap";
			this.btn_Giris.UseVisualStyleBackColor = false;
			this.btn_Giris.Click += new System.EventHandler(this.btn_Giris_Click);
			// 
			// btn_Cikis
			// 
			this.btn_Cikis.BackColor = System.Drawing.Color.White;
			this.btn_Cikis.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btn_Cikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_Cikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Cikis.ForeColor = System.Drawing.Color.Red;
			this.btn_Cikis.Location = new System.Drawing.Point(152, 195);
			this.btn_Cikis.Margin = new System.Windows.Forms.Padding(2);
			this.btn_Cikis.Name = "btn_Cikis";
			this.btn_Cikis.Size = new System.Drawing.Size(55, 32);
			this.btn_Cikis.TabIndex = 4;
			this.btn_Cikis.Text = "Çıkış";
			this.btn_Cikis.UseVisualStyleBackColor = false;
			// 
			// Frm_Login
			// 
			this.AcceptButton = this.btn_Giris;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.CancelButton = this.btn_Cikis;
			this.ClientSize = new System.Drawing.Size(511, 390);
			this.Controls.Add(this.btn_Cikis);
			this.Controls.Add(this.btn_Giris);
			this.Controls.Add(this.txt_KullaniciAdi);
			this.Controls.Add(this.txt_Sifre);
			this.Controls.Add(this.lbl_KullaniciAdi);
			this.Controls.Add(this.lbl_Sifre);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "Frm_Login";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "HBYS Personel Giriş Ekranı";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lbl_Sifre;
		private System.Windows.Forms.Label lbl_KullaniciAdi;
		private System.Windows.Forms.TextBox txt_Sifre;
		private System.Windows.Forms.TextBox txt_KullaniciAdi;
		private System.Windows.Forms.Button btn_Giris;
		private System.Windows.Forms.Button btn_Cikis;
	}
}

