using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class GirisForm : Form
    {
        // Veritabanı dosyasının adı (exe ile aynı klasörde oluşur)
        public static string dbName = "oyun.db";

        // Diğer formlar bağlantıya GirisForm.getConnection() ile ulaşır
        public static Func<SQLiteConnection> getConnection = () => new SQLiteConnection($"Data Source = {dbName}");

        // "resimler" klasöründeki resmi yükler, diğer formlar da kullanır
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

        // Form açılırken veritabanını hazırla
        private void GirisForm_Load(object sender, EventArgs e)
        {
            VeritabaniOlustur();
            picKarakter.Image = ResimYukle("oyuncu.png");
        }

        // Veritabanı dosyasını ve tabloları oluşturur
        private void VeritabaniOlustur()
        {
            try
            {
                // Dosya yoksa boş bir veritabanı dosyası oluştur
                if (!File.Exists(dbName))
                {
                    SQLiteConnection.CreateFile(dbName);
                }

                using (SQLiteConnection con = getConnection())
                {
                    con.Open();
                    SQLiteCommand komut = new SQLiteCommand(con);

                    // Kullanıcılar tablosu
                    komut.CommandText = "CREATE TABLE IF NOT EXISTS kullanicilar (" +
                                        "id INTEGER PRIMARY KEY, " +
                                        "kullanici_adi TEXT NOT NULL UNIQUE, " +
                                        "sifre TEXT NOT NULL)";
                    komut.ExecuteNonQuery();

                    // Skorlar tablosu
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

        // Kutular boşsa uyarı verir ve false döndürür
        private bool AlanlarDoluMu()
        {
            if (txtKullaniciAdi.Text.Trim() == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return false;
            }

            return true;
        }

        // Kayıt Ol butonu
        private void btnKayit_Click(object sender, EventArgs e)
        {
            // Alanlar boşsa devam etme
            if (!AlanlarDoluMu())
            {
                return;
            }

            try
            {
                using (SQLiteConnection con = getConnection())
                {
                    con.Open();

                    // Önce bu kullanıcı adı daha önce alınmış mı diye bak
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

                    // Yeni kullanıcıyı tabloya ekle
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

        // Giriş Yap butonu
        private void btnGiris_Click(object sender, EventArgs e)
        {
            // Alanlar boşsa devam etme
            if (!AlanlarDoluMu())
            {
                return;
            }

            // Giriş yapan kullanıcının bilgileri (0 = kullanıcı bulunamadı)
            int kullaniciId = 0;
            string kullaniciAdi = "";

            try
            {
                using (SQLiteConnection con = getConnection())
                {
                    con.Open();

                    // Kullanıcı adı ve şifresi eşleşen kaydı ara
                    SQLiteCommand komut = new SQLiteCommand(con);
                    komut.CommandText = "SELECT id, kullanici_adi FROM kullanicilar WHERE kullanici_adi = @adi AND sifre = @sifre";
                    komut.Parameters.AddWithValue("@adi", txtKullaniciAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@sifre", txtSifre.Text);

                    // Kayıt bulunduysa bilgilerini değişkenlere al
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

            // Sonuca göre mesaj göster
            if (kullaniciId > 0)
            {
                // MenuForm'u oluştur ve kullanıcı bilgilerini aktar
                MenuForm menuForm = new MenuForm();
                menuForm.kullaniciId = kullaniciId;
                menuForm.kullaniciAdi = kullaniciAdi;

                // Giriş formunu gizle, menüyü aç (menü kapanana kadar burada bekler)
                this.Hide();
                menuForm.ShowDialog();

                // Menü kapanınca programı da kapat
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
            }
        }
    }
}
