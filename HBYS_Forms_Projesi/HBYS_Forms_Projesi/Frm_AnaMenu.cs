using System;
using System.Windows.Forms;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_AnaMenu : Form
	{
		public Frm_AnaMenu()
		{
			InitializeComponent();
		}
		private void btnSide_HastaKabul_Click(object sender, EventArgs e)
		{
			Frm_HastaKayit hastaFormu = new Frm_HastaKayit();
			hastaFormu.Show();
		}
		private void btnSide_Randevu_Click(object sender, EventArgs e)
		{
			Frm_Randevu randevuFormu = new Frm_Randevu();
			randevuFormu.Show();
		}
		private void btnSide_Muhasebe_Click(object sender, EventArgs e)
		{
			Frm_Fatura faturaFormu = new Frm_Fatura();
			faturaFormu.Show();
		}
		private void btnSide_PersonelIK_Click(object sender, EventArgs e)
		{
			Frm_Personel personelFormu = new Frm_Personel();
			personelFormu.Show();
		}
		private void btnSide_StokEnvanter_Click(object sender, EventArgs e)
		{
			Frm_Stok stokFormu = new Frm_Stok();
			stokFormu.Show();
		}
		private void btnSide_YoneticiPanel_Click(object sender, EventArgs e)
		{
			Frm_Yonetici yoneticiFormu = new Frm_Yonetici();
			yoneticiFormu.Show();
		}
		private void btnSide_TibbiKayit_Click(object sender, EventArgs e)
		{
			Frm_TibbiKayit tibbiForm = new Frm_TibbiKayit();
			tibbiForm.Show();
		}
		private void btnSide_Cikis_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}