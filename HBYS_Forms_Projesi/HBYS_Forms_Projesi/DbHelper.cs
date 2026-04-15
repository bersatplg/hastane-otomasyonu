using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System;

namespace HBYS_Forms_Projesi
{
	public static class DbHelper
	{
		private static string connectionString = @"Data Source=159.253.37.34\MSSQLSERVER2019;Initial Catalog=bersatop_HBYS_DB;User ID=bersatop_admin;Password=3000Bersa.;Encrypt=True;TrustServerCertificate=True;";

		public static SqlConnection GetConnection()
		{
			return new SqlConnection(connectionString);
		}

		public static int ExecuteCommand(string query, SqlParameter[] parameters = null)
		{
			using (SqlConnection connection = GetConnection())
			{
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					try
					{
						connection.Open();
						if (parameters != null)
						{
							command.Parameters.AddRange(parameters);
						}
						return command.ExecuteNonQuery();
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Sunucuya Bağlanılamadı!\nHata: " + ex.Message,
										"Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return -1;
					}
				}
			}
		}

		public static DataTable GetData(string query, SqlParameter[] parameters = null)
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = GetConnection())
			{
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					try
					{
						connection.Open();
						if (parameters != null)
						{
							command.Parameters.AddRange(parameters);
						}
						SqlDataAdapter adapter = new SqlDataAdapter(command);
						adapter.Fill(dt);
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Veri Çekilemedi!\nHata: " + ex.Message,
										"Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
			return dt;
		}


		public static void LogKaydet(string islemTuru, string aciklama)
		{
			try
			{
				string kullanici = "Admin";

				string query = "INSERT INTO [bersatop_admin].[SistemLoglari] (IslemTarihi, Kullanici, IslemTuru, Aciklama) VALUES (GETDATE(), @k, @t, @a)";

				SqlParameter[] p = {
					new SqlParameter("@k", kullanici),
					new SqlParameter("@t", islemTuru),
					new SqlParameter("@a", aciklama)
				};

				ExecuteCommand(query, p);
			}
			catch { /* Log hatası akışı bozmasın */ }
		}
	}
}