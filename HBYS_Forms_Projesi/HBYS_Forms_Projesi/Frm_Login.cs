using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Login : Form
	{
		public Frm_Login()
		{
			InitializeComponent();
		}

		private void btn_Giris_Click(object sender, EventArgs e)
		{
			string kullaniciAdi = txt_KullaniciAdi.Text;
			string sifre = txt_Sifre.Text;

			if (kullaniciAdi == "admin" && sifre == "123")
			{
				MessageBox.Show("Giriş Başarılı!");

				Frm_AnaMenu anaMenu = new Frm_AnaMenu();
				anaMenu.Show();
				this.Hide(); 
			}
			else
			{
				MessageBox.Show("Kullanıcı Adı veya Şifre Hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
