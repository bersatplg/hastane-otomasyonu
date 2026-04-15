using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace HBYS_Forms_Projesi
{
	public partial class Frm_Stok : Form
	{
		private int SeciliStokID = -1;

		public Frm_Stok()
		{
			InitializeComponent();
		}

		private void Frm_Stok_Load(object sender, EventArgs e)
		{
			dgv_Stok.DataBindingComplete += dgv_Stok_DataBindingComplete;
			dgv_Stok.CellDoubleClick += dgv_Stok_CellDoubleClick;

			KategorileriDoldur();
			StokListesiniGetir();
			Ortala();
		}

		private void Frm_Stok_Resize(object sender, EventArgs e)
		{
			Ortala();
		}

		private void Ortala()
		{
			if (this.Controls.ContainsKey("pnl_Orta"))
			{
				Control pnl = this.Controls["pnl_Orta"];
				pnl.Left = (this.ClientSize.Width - pnl.Width) / 2;
				pnl.Top = (this.ClientSize.Height - pnl.Height) / 2;
			}
		}
		private void KategorileriDoldur()
		{
			string query = @"
                SELECT KategoriID, KategoriAdi 
                FROM Kategori 
                WHERE KategoriAdi IN ('İlaç', 'İlaçlar', 'Tıbbi Sarf Malzeme', 'Cihaz ve Demirbaş', 'Laboratuvar', 'Demirbaş ve Cihazlar')";
			DataTable dt = DbHelper.GetData(query);

			if (dt.Rows.Count > 0)
			{
				cmb_Kategori.DisplayMember = "KategoriAdi";
				cmb_Kategori.ValueMember = "KategoriID";
				cmb_Kategori.DataSource = dt;
				cmb_Kategori.SelectedIndex = -1;
			}
			else
			{
				cmb_Kategori.DataSource = null;
			}
		}

		private void StokListesiniGetir()
		{
			string query = @"
                SELECT 
                    s.StokID,
                    s.UrunAdi,
                    k.KategoriAdi,
                    s.Miktar,
                    s.Birim,
                    s.Birim_Fiyat,
                    s.Tedarikci,
                    s.KategoriID 
                FROM Stok s
                LEFT JOIN Kategori k ON s.KategoriID = k.KategoriID
                ORDER BY s.UrunAdi ASC";

			dgv_Stok.DataSource = null;
			dgv_Stok.DataSource = DbHelper.GetData(query);

			if (dgv_Stok.Columns.Contains("StokID")) dgv_Stok.Columns["StokID"].Visible = false;
			if (dgv_Stok.Columns.Contains("KategoriID")) dgv_Stok.Columns["KategoriID"].Visible = false;
		}

		private void dgv_Stok_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			if (dgv_Stok.Rows.Count == 0) return;

			dgv_Stok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			dgv_Stok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv_Stok.RowHeadersVisible = false;
			dgv_Stok.EnableHeadersVisualStyles = false;
			dgv_Stok.RowTemplate.Height = 30;

			dgv_Stok.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
			dgv_Stok.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
			dgv_Stok.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
			dgv_Stok.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Stok.ColumnHeadersHeight = 40;

			foreach (DataGridViewColumn col in dgv_Stok.Columns)
			{
				col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}

			string[] solaYaslanacaklar = { "UrunAdi", "Tedarikci", "KategoriAdi" };
			foreach (string s in solaYaslanacaklar)
			{
				if (dgv_Stok.Columns.Contains(s))
				{
					dgv_Stok.Columns[s].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
					dgv_Stok.Columns[s].DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
				}
			}

			if (dgv_Stok.Columns.Contains("Birim_Fiyat"))
			{
				dgv_Stok.Columns["Birim_Fiyat"].DefaultCellStyle.Format = "C2";
				dgv_Stok.Columns["Birim_Fiyat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			string[] fitCols = { "KategoriAdi", "Miktar", "Birim", "Birim_Fiyat" };
			foreach (string s in fitCols)
			{
				if (dgv_Stok.Columns.Contains(s))
					dgv_Stok.Columns[s].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			}

			if (dgv_Stok.Columns.Contains("UrunAdi"))
			{
				dgv_Stok.Columns["UrunAdi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgv_Stok.Columns["UrunAdi"].MinimumWidth = 150;
			}
			if (dgv_Stok.Columns.Contains("Tedarikci")) dgv_Stok.Columns["Tedarikci"].Width = 150;

			if (dgv_Stok.Columns.Contains("UrunAdi")) dgv_Stok.Columns["UrunAdi"].HeaderText = "Ürün Adı";
			if (dgv_Stok.Columns.Contains("KategoriAdi")) dgv_Stok.Columns["KategoriAdi"].HeaderText = "Kategori";
			if (dgv_Stok.Columns.Contains("Miktar")) dgv_Stok.Columns["Miktar"].HeaderText = "Miktar";
			if (dgv_Stok.Columns.Contains("Birim")) dgv_Stok.Columns["Birim"].HeaderText = "Birim";
			if (dgv_Stok.Columns.Contains("Birim_Fiyat")) dgv_Stok.Columns["Birim_Fiyat"].HeaderText = "Birim Fiyat";
			if (dgv_Stok.Columns.Contains("Tedarikci")) dgv_Stok.Columns["Tedarikci"].HeaderText = "Tedarikçi";
		}

		private void btn_Kaydet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txt_UrunAdi.Text) || cmb_Kategori.SelectedValue == null)
			{
				MessageBox.Show("Ürün Adı ve Kategori zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!int.TryParse(txt_Miktar.Text, out int miktar))
			{
				MessageBox.Show("Miktar sayısal olmalıdır.", "Hata");
				return;
			}
			if (!decimal.TryParse(txt_BirimFiyat.Text, out decimal fiyat))
			{
				MessageBox.Show("Birim fiyat sayısal olmalıdır.", "Hata");
				return;
			}

			string query = @"INSERT INTO Stok (UrunAdi, KategoriID, Miktar, Birim, Birim_Fiyat, Tedarikci) 
                             VALUES (@ad, @katID, @miktar, @birim, @fiyat, @tedarikci)";

			SqlParameter[] p = {
				new SqlParameter("@ad", txt_UrunAdi.Text),
				new SqlParameter("@katID", cmb_Kategori.SelectedValue),
				new SqlParameter("@miktar", miktar),
				new SqlParameter("@birim", txt_Birim.Text),
				new SqlParameter("@fiyat", fiyat),
				new SqlParameter("@tedarikci", txt_Tedarikci.Text)
			};

			if (DbHelper.ExecuteCommand(query, p) > 0)
			{
				MessageBox.Show("Ürün kaydedildi.", "Başarılı");
				try { DbHelper.LogKaydet("Stok Ekleme", txt_UrunAdi.Text + " (" + miktar + " adet) stoğa eklendi."); } catch { }

				StokListesiniGetir();
				Temizle();
			}
		}

		private void btn_Guncelle_Click(object sender, EventArgs e)
		{
			if (SeciliStokID == -1)
			{
				MessageBox.Show("Lütfen listeden güncellenecek ürünü seçiniz.", "Uyarı");
				return;
			}

			if (!int.TryParse(txt_Miktar.Text, out int miktar) || !decimal.TryParse(txt_BirimFiyat.Text, out decimal fiyat))
			{
				MessageBox.Show("Miktar ve Fiyat sayısal olmalıdır.", "Hata");
				return;
			}

			string query = @"UPDATE Stok SET 
                             UrunAdi=@ad, KategoriID=@katID, Miktar=@miktar, 
                             Birim=@birim, Birim_Fiyat=@fiyat, Tedarikci=@tedarikci 
                             WHERE StokID=@id";

			SqlParameter[] p = {
				new SqlParameter("@ad", txt_UrunAdi.Text),
				new SqlParameter("@katID", cmb_Kategori.SelectedValue),
				new SqlParameter("@miktar", miktar),
				new SqlParameter("@birim", txt_Birim.Text),
				new SqlParameter("@fiyat", fiyat),
				new SqlParameter("@tedarikci", txt_Tedarikci.Text),
				new SqlParameter("@id", SeciliStokID)
			};

			if (DbHelper.ExecuteCommand(query, p) > 0)
			{
				MessageBox.Show("Ürün güncellendi.", "Başarılı");

				try { DbHelper.LogKaydet("Stok Güncelleme", txt_UrunAdi.Text + " ürün bilgileri güncellendi."); } catch { }

				StokListesiniGetir();
				Temizle();
			}
		}

		private void btn_Sil_Click(object sender, EventArgs e)
		{
			if (SeciliStokID == -1)
			{
				MessageBox.Show("Lütfen silinecek ürünü seçiniz.", "Uyarı");
				return;
			}

			if (MessageBox.Show("Bu stok kaydını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				string silinenUrunAdi = txt_UrunAdi.Text;

				string query = "DELETE FROM Stok WHERE StokID=@id";
				SqlParameter[] p = { new SqlParameter("@id", SeciliStokID) };

				if (DbHelper.ExecuteCommand(query, p) > 0)
				{
					MessageBox.Show("Ürün silindi.", "Başarılı");

					try { DbHelper.LogKaydet("Stok Silme", silinenUrunAdi + " (ID: " + SeciliStokID + ") stoktan silindi."); } catch { }

					StokListesiniGetir();
					Temizle();
				}
			}
		}

		private void dgv_Stok_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				try
				{
					DataGridViewRow row = dgv_Stok.Rows[e.RowIndex];
					Func<string, string> GetVal = (col) =>
						(dgv_Stok.Columns.Contains(col) && row.Cells[col].Value != DBNull.Value) ? row.Cells[col].Value.ToString() : "";

					if (dgv_Stok.Columns.Contains("StokID") && row.Cells["StokID"].Value != DBNull.Value)
						SeciliStokID = Convert.ToInt32(row.Cells["StokID"].Value);

					txt_UrunAdi.Text = GetVal("UrunAdi");
					txt_Miktar.Text = GetVal("Miktar");
					txt_Birim.Text = GetVal("Birim");

					if (dgv_Stok.Columns.Contains("Birim_Fiyat") && row.Cells["Birim_Fiyat"].Value != DBNull.Value)
						txt_BirimFiyat.Text = row.Cells["Birim_Fiyat"].Value.ToString();

					txt_Tedarikci.Text = GetVal("Tedarikci");

					if (dgv_Stok.Columns.Contains("KategoriID") && row.Cells["KategoriID"].Value != DBNull.Value)
					{
						cmb_Kategori.SelectedValue = row.Cells["KategoriID"].Value;
					}
					else if (dgv_Stok.Columns.Contains("KategoriAdi") && row.Cells["KategoriAdi"].Value != DBNull.Value)
					{
						cmb_Kategori.Text = row.Cells["KategoriAdi"].Value.ToString();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Veri aktarılırken hata: " + ex.Message);
				}
			}
		}

		private void Temizle()
		{
			txt_UrunAdi.Clear();
			txt_Miktar.Clear();
			txt_Birim.Clear();
			txt_BirimFiyat.Clear();
			txt_Tedarikci.Clear();
			cmb_Kategori.SelectedIndex = -1;
			SeciliStokID = -1;
		}
	}
}