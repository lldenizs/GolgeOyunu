using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GolgeOyunu
{
    public partial class SonucForm : Form
    {
        public int kullaniciId;
        public int puan;
        public int seviye;
        public int sure;

        public SonucForm()
        {
            InitializeComponent();
        }

        private void SonucForm_Load(object sender, EventArgs e)
        {
            if (seviye == 0)
            {
                lblSonuc.Text = "Son 10 skorun";
            }
            else
            {
                lblSonuc.Text = "Puan: " + puan + "   Seviye: " + seviye + "   Süre: " + sure + " sn";
            }

            SkorlariGetir();
        }

        private void SkorlariGetir()
        {
            List<int> puanlar = new List<int>();

            try
            {
                using (SQLiteConnection con = GirisForm.getConnection())
                {
                    con.Open();

                    SQLiteCommand komut = new SQLiteCommand(con);
                    komut.CommandText = "SELECT puan, seviye, sure, tarih FROM skorlar " +
                                        "WHERE kullanici_id = @kullaniciId ORDER BY id DESC LIMIT 10";
                    komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                    dgvSkorlar.Rows.Clear();

                    SQLiteDataReader okuyucu = komut.ExecuteReader();
                    while (okuyucu.Read())
                    {
                        dgvSkorlar.Rows.Add(okuyucu["puan"], okuyucu["seviye"], okuyucu["sure"], okuyucu["tarih"]);
                        puanlar.Add(Convert.ToInt32(okuyucu["puan"]));
                    }
                    okuyucu.Close();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Skorlar okunamadı: " + hata.Message);
            }

            GrafigiCiz(puanlar);
        }

        private void GrafigiCiz(List<int> puanlar)
        {
            chart1.Series[0].ChartType = SeriesChartType.Line;
            chart1.Series[0].Points.Clear();

            int oyunNo = 1;
            for (int i = puanlar.Count - 1; i >= 0; i--)
            {
                chart1.Series[0].Points.AddXY(oyunNo, puanlar[i]);
                oyunNo++;
            }
        }
    }
}
