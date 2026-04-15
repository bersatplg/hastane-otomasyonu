namespace HBYS_Forms_Projesi
{
	partial class Frm_TibbiKayit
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_TibbiKayit));
			this.grp_Liste = new System.Windows.Forms.GroupBox();
			this.dgv_Bekleyenler = new System.Windows.Forms.DataGridView();
			this.grp_HastaBilgi = new System.Windows.Forms.GroupBox();
			this.txt_Sikayet = new System.Windows.Forms.TextBox();
			this.txt_AdSoyad = new System.Windows.Forms.TextBox();
			this.txt_TC = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.grp_Muayene = new System.Windows.Forms.GroupBox();
			this.btn_Gecmis = new System.Windows.Forms.Button();
			this.btn_Kaydet = new System.Windows.Forms.Button();
			this.rtb_Recete = new System.Windows.Forms.RichTextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.txt_Tani = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.grp_Liste.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgv_Bekleyenler)).BeginInit();
			this.grp_HastaBilgi.SuspendLayout();
			this.grp_Muayene.SuspendLayout();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// grp_Liste
			// 
			this.grp_Liste.BackColor = System.Drawing.Color.Transparent;
			this.grp_Liste.Controls.Add(this.dgv_Bekleyenler);
			this.grp_Liste.Location = new System.Drawing.Point(151, 124);
			this.grp_Liste.Name = "grp_Liste";
			this.grp_Liste.Size = new System.Drawing.Size(423, 473);
			this.grp_Liste.TabIndex = 0;
			this.grp_Liste.TabStop = false;
			// 
			// dgv_Bekleyenler
			// 
			this.dgv_Bekleyenler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_Bekleyenler.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_Bekleyenler.Location = new System.Drawing.Point(3, 16);
			this.dgv_Bekleyenler.Name = "dgv_Bekleyenler";
			this.dgv_Bekleyenler.Size = new System.Drawing.Size(417, 454);
			this.dgv_Bekleyenler.TabIndex = 0;
			// 
			// grp_HastaBilgi
			// 
			this.grp_HastaBilgi.BackColor = System.Drawing.Color.Transparent;
			this.grp_HastaBilgi.Controls.Add(this.txt_Sikayet);
			this.grp_HastaBilgi.Controls.Add(this.txt_AdSoyad);
			this.grp_HastaBilgi.Controls.Add(this.txt_TC);
			this.grp_HastaBilgi.Controls.Add(this.label3);
			this.grp_HastaBilgi.Controls.Add(this.label2);
			this.grp_HastaBilgi.Controls.Add(this.label1);
			this.grp_HastaBilgi.Location = new System.Drawing.Point(151, 26);
			this.grp_HastaBilgi.Name = "grp_HastaBilgi";
			this.grp_HastaBilgi.Size = new System.Drawing.Size(423, 100);
			this.grp_HastaBilgi.TabIndex = 1;
			this.grp_HastaBilgi.TabStop = false;
			this.grp_HastaBilgi.Text = "Hasta Bilgileri";
			// 
			// txt_Sikayet
			// 
			this.txt_Sikayet.Location = new System.Drawing.Point(117, 69);
			this.txt_Sikayet.Name = "txt_Sikayet";
			this.txt_Sikayet.Size = new System.Drawing.Size(128, 20);
			this.txt_Sikayet.TabIndex = 5;
			// 
			// txt_AdSoyad
			// 
			this.txt_AdSoyad.Location = new System.Drawing.Point(117, 39);
			this.txt_AdSoyad.Name = "txt_AdSoyad";
			this.txt_AdSoyad.Size = new System.Drawing.Size(128, 20);
			this.txt_AdSoyad.TabIndex = 4;
			// 
			// txt_TC
			// 
			this.txt_TC.Location = new System.Drawing.Point(117, 12);
			this.txt_TC.Name = "txt_TC";
			this.txt_TC.Size = new System.Drawing.Size(128, 20);
			this.txt_TC.TabIndex = 3;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label3.Location = new System.Drawing.Point(11, 73);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(67, 16);
			this.label3.TabIndex = 2;
			this.label3.Text = "Şikayeti:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label2.Location = new System.Drawing.Point(11, 43);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(87, 16);
			this.label2.TabIndex = 1;
			this.label2.Text = "Adı Soyadı:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label1.Location = new System.Drawing.Point(11, 16);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "TC Kimlik No:";
			// 
			// grp_Muayene
			// 
			this.grp_Muayene.BackColor = System.Drawing.Color.Transparent;
			this.grp_Muayene.Controls.Add(this.btn_Gecmis);
			this.grp_Muayene.Controls.Add(this.btn_Kaydet);
			this.grp_Muayene.Controls.Add(this.rtb_Recete);
			this.grp_Muayene.Controls.Add(this.label5);
			this.grp_Muayene.Controls.Add(this.txt_Tani);
			this.grp_Muayene.Controls.Add(this.label4);
			this.grp_Muayene.ForeColor = System.Drawing.Color.Black;
			this.grp_Muayene.Location = new System.Drawing.Point(577, 26);
			this.grp_Muayene.Name = "grp_Muayene";
			this.grp_Muayene.Size = new System.Drawing.Size(694, 165);
			this.grp_Muayene.TabIndex = 2;
			this.grp_Muayene.TabStop = false;
			this.grp_Muayene.Text = "Muayene";
			// 
			// btn_Gecmis
			// 
			this.btn_Gecmis.BackColor = System.Drawing.Color.DarkOrange;
			this.btn_Gecmis.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Gecmis.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.btn_Gecmis.Location = new System.Drawing.Point(535, 20);
			this.btn_Gecmis.Name = "btn_Gecmis";
			this.btn_Gecmis.Size = new System.Drawing.Size(124, 94);
			this.btn_Gecmis.TabIndex = 6;
			this.btn_Gecmis.Text = "Hastanın Geçmişi";
			this.btn_Gecmis.UseVisualStyleBackColor = false;
			this.btn_Gecmis.Click += new System.EventHandler(this.btn_Gecmis_Click);
			// 
			// btn_Kaydet
			// 
			this.btn_Kaydet.BackColor = System.Drawing.Color.DarkGray;
			this.btn_Kaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btn_Kaydet.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.btn_Kaydet.Location = new System.Drawing.Point(395, 19);
			this.btn_Kaydet.Name = "btn_Kaydet";
			this.btn_Kaydet.Size = new System.Drawing.Size(124, 94);
			this.btn_Kaydet.TabIndex = 5;
			this.btn_Kaydet.Text = "Muayeneyi Kaydet / Bitir";
			this.btn_Kaydet.UseVisualStyleBackColor = false;
			this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
			// 
			// rtb_Recete
			// 
			this.rtb_Recete.Location = new System.Drawing.Point(161, 59);
			this.rtb_Recete.Name = "rtb_Recete";
			this.rtb_Recete.Size = new System.Drawing.Size(154, 85);
			this.rtb_Recete.TabIndex = 4;
			this.rtb_Recete.Text = "";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label5.Location = new System.Drawing.Point(25, 59);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(123, 16);
			this.label5.TabIndex = 2;
			this.label5.Text = "Reçete / Tedavi:";
			// 
			// txt_Tani
			// 
			this.txt_Tani.Location = new System.Drawing.Point(161, 22);
			this.txt_Tani.Multiline = true;
			this.txt_Tani.Name = "txt_Tani";
			this.txt_Tani.Size = new System.Drawing.Size(154, 20);
			this.txt_Tani.TabIndex = 1;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label4.Location = new System.Drawing.Point(25, 26);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(102, 16);
			this.label4.TabIndex = 0;
			this.label4.Text = "Tanı / Teşhis:";
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.panel1.Controls.Add(this.grp_HastaBilgi);
			this.panel1.Controls.Add(this.grp_Muayene);
			this.panel1.Controls.Add(this.grp_Liste);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1287, 668);
			this.panel1.TabIndex = 3;
			// 
			// Frm_TibbiKayit
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1287, 668);
			this.Controls.Add(this.panel1);
			this.DoubleBuffered = true;
			this.Name = "Frm_TibbiKayit";
			this.Text = "Tıbbi Kayıt";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Frm_TibbiKayit_Load);
			this.grp_Liste.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgv_Bekleyenler)).EndInit();
			this.grp_HastaBilgi.ResumeLayout(false);
			this.grp_HastaBilgi.PerformLayout();
			this.grp_Muayene.ResumeLayout(false);
			this.grp_Muayene.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox grp_Liste;
		private System.Windows.Forms.DataGridView dgv_Bekleyenler;
		private System.Windows.Forms.GroupBox grp_HastaBilgi;
		private System.Windows.Forms.TextBox txt_Sikayet;
		private System.Windows.Forms.TextBox txt_AdSoyad;
		private System.Windows.Forms.TextBox txt_TC;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox grp_Muayene;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox txt_Tani;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.RichTextBox rtb_Recete;
		private System.Windows.Forms.Button btn_Gecmis;
		private System.Windows.Forms.Button btn_Kaydet;
		private System.Windows.Forms.Panel panel1;
	}
}