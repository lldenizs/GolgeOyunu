using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GolgeOyunu
{
    public partial class SonucForm : Form
    {
        // Bu değişkenlere form açılmadan önce değer atanır
        // (menüden açılınca sadece kullaniciId gelir, seviye 0 kalır)
        public int kullaniciId;
        public int puan;
        public int seviye;
        public int sure;

        public SonucForm()
        {
            InitializeComponent();
        }

        // Form açılırken sonucu, tabloyu ve grafiği hazırla
        private void SonucForm_Load(object sender, EventArgs e)
        {
            // seviye 0 ise oyun oynanmadı, "Skorlar" menüsünden gelindi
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

        // Son 10 skoru veritabanından çekip tabloya ve grafiğe ekler
        private void SkorlariGetir()
        {
            // Grafik için puanları burada topla (en yeni oyun en başta)
            List<int> puanlar = new List<int>();

            try
            {
                using (SQLiteConnection con = GirisForm.getConnection())
                {
                    con.Open();

                    // id büyükten küçüğe: en son oynanan oyun en üstte gelir
                    SQLiteCommand komut = new SQLiteCommand(con);
                    komut.CommandText = "SELECT puan, seviye, sure, tarih FROM skorlar " +
                                        "WHERE kullanici_id = @kullaniciId ORDER BY id DESC LIMIT 10";
                    komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                    dgvSkorlar.Rows.Clear();

                    // Her kayıt için tabloya bir satır ekle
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

        // Puanları çizgi grafiğe ekler
        private void GrafigiCiz(List<int> puanlar)
        {
            chart1.Series[0].ChartType = SeriesChartType.Line;
            chart1.Series[0].Points.Clear();

            // Grafik eskiden yeniye gitsin diye listeyi sondan başa doğru oku
            int oyunNo = 1;
            for (int i = puanlar.Count - 1; i >= 0; i--)
            {
                chart1.Series[0].Points.AddXY(oyunNo, puanlar[i]);
                oyunNo++;
            }
        }
    }
}
