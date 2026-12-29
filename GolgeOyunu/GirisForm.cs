using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class GirisForm : Form
    {
        public static string dbName = "oyun.db";

        public static Func<SQLiteConnection> getConnection = () => new SQLiteConnection($"Data Source = {dbName}");

        public static Image ResimYukle(string dosyaAdi)
        {
            try
            {
                return Image.FromFile("resimler\\" + dosyaAdi);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Resim yüklenemedi: " + hata.Message);
                return null;
            }
        }

        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
            VeritabaniOlustur();
            picKarakter.Image = ResimYukle("oyuncu.png");
        }

        private void VeritabaniOlustur()
        {
            try
            {
                if (!File.Exists(dbName))
                {
                    SQLiteConnection.CreateFile(dbName);
                }

                using (SQLiteConnection con = getConnection())
                {
                    con.Open();
                    SQLiteCommand komut = new SQLiteCommand(con);

                    komut.CommandText = "CREATE TABLE IF NOT EXISTS kullanicilar (" +
                                        "id INTEGER PRIMARY KEY, " +
                                        "kullanici_adi TEXT NOT NULL UNIQUE, " +
                                        "sifre TEXT NOT NULL)";
                    komut.ExecuteNonQuery();

                    komut.CommandText = "CREATE TABLE IF NOT EXISTS skorlar (" +
                                        "id INTEGER PRIMARY KEY, " +
                                        "kullanici_id INTEGER NOT NULL, " +
                                        "puan INTEGER NOT NULL, " +
                                        "seviye INTEGER NOT NULL, " +
                                        "sure INTEGER NOT NULL, " +
                                        "tarih TEXT NOT NULL)";
                    komut.ExecuteNonQuery();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        private bool AlanlarDoluMu()
        {
            if (txtKullaniciAdi.Text.Trim() == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return false;
            }

            return true;
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu())
            {
                return;
            }

            try
            {
                using (SQLiteConnection con = getConnection())
                {
                    con.Open();

                    SQLiteCommand kontrolKomutu = new SQLiteCommand(con);
                    kontrolKomutu.CommandText = "SELECT id FROM kullanicilar WHERE kullanici_adi = @adi";
                    kontrolKomutu.Parameters.AddWithValue("@adi", txtKullaniciAdi.Text.Trim());

                    SQLiteDataReader okuyucu = kontrolKomutu.ExecuteReader();
                    bool kullaniciVar = okuyucu.Read();
                    okuyucu.Close();

                    if (kullaniciVar)
                    {
                        MessageBox.Show("Bu kullanıcı adı zaten alınmış.");
                        return;
                    }

                    SQLiteCommand ekleKomutu = new SQLiteCommand(con);
                    ekleKomutu.CommandText = "INSERT INTO kullanicilar (kullanici_adi, sifre) VALUES (@adi, @sifre)";
                    ekleKomutu.Parameters.AddWithValue("@adi", txtKullaniciAdi.Text.Trim());
                    ekleKomutu.Parameters.AddWithValue("@sifre", txtSifre.Text);
                    ekleKomutu.ExecuteNonQuery();

                    MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsin.");
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt hatası: " + hata.Message);
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu())
            {
                return;
            }

            int kullaniciId = 0;
            string kullaniciAdi = "";

            try
            {
                using (SQLiteConnection con = getConnection())
                {
                    con.Open();

                    SQLiteCommand komut = new SQLiteCommand(con);
                    komut.CommandText = "SELECT id, kullanici_adi FROM kullanicilar WHERE kullanici_adi = @adi AND sifre = @sifre";
                    komut.Parameters.AddWithValue("@adi", txtKullaniciAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@sifre", txtSifre.Text);

                    SQLiteDataReader okuyucu = komut.ExecuteReader();
                    if (okuyucu.Read())
                    {
                        kullaniciId = Convert.ToInt32(okuyucu["id"]);
                        kullaniciAdi = okuyucu["kullanici_adi"].ToString();
                    }
                    okuyucu.Close();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Giriş hatası: " + hata.Message);
                return;
            }

            if (kullaniciId > 0)
            {
                MenuForm menuForm = new MenuForm();
                menuForm.kullaniciId = kullaniciId;
                menuForm.kullaniciAdi = kullaniciAdi;

                this.Hide();
                menuForm.ShowDialog();

                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
            }
        }
    }
}
