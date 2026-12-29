using System;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class MenuForm : Form
    {
        // GirisForm bu değişkenlere form açılmadan önce değer atar
        public int kullaniciId;
        public string kullaniciAdi;

        public MenuForm()
        {
            InitializeComponent();
        }

        // Form açılırken karşılama yazısını hazırla
        private void MenuForm_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = "Hoş geldin, " + kullaniciAdi;

            // Yazının uzunluğu isme göre değiştiği için Label'ı yatayda ortala
            lblHosgeldin.Left = (this.ClientSize.Width - lblHosgeldin.Width) / 2;

            // Kuralların yanındaki resimler
            picOyuncu.Image = GirisForm.ResimYukle("oyuncu.png");
            picGolge.Image = GirisForm.ResimYukle("golge.png");
            picAltin.Image = GirisForm.ResimYukle("altin.png");

            // Başta Normal hız seçili olsun
            cmbHiz.SelectedIndex = 1;
        }

        // Oyun > Yeni Oyun
        private void menuYeniOyun_Click(object sender, EventArgs e)
        {
            // OyunForm'u oluştur, kullanıcı bilgilerini aktar ve aç
            OyunForm oyunForm = new OyunForm();
            oyunForm.kullaniciId = kullaniciId;
            oyunForm.kullaniciAdi = kullaniciAdi;

            // Ayarları da aktar: 0 = Yavaş, 1 = Normal, 2 = Hızlı
            int[] hizlar = { 8, 12, 16 };
            oyunForm.hiz = hizlar[cmbHiz.SelectedIndex];
            oyunForm.alanlariGoster = chkAlanlar.Checked;

            oyunForm.ShowDialog();
        }

        // Oyun > Son Oyunu İzle
        private void menuSonOyunuIzle_Click(object sender, EventArgs e)
        {
            // Bu kullanıcının kayıtlı oyunu yoksa uyar
            if (!File.Exists(OyunForm.TekrarDosyasi(kullaniciId)))
            {
                MessageBox.Show("Henüz izlenecek bir oyun yok. Önce bir oyun oyna.");
                return;
            }

            TekrarForm tekrarForm = new TekrarForm();
            tekrarForm.kullaniciId = kullaniciId;
            tekrarForm.ShowDialog();
        }

        // Skorlar
        private void menuSkorlar_Click(object sender, EventArgs e)
        {
            // SonucForm'u sadece kullanıcı bilgisiyle aç (son skorları gösterir)
            SonucForm sonucForm = new SonucForm();
            sonucForm.kullaniciId = kullaniciId;
            sonucForm.ShowDialog();
        }

        // Çıkış: menüyü kapat (GirisForm da ardından kapanır)
        private void menuCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
