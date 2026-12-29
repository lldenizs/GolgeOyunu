using System;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class MenuForm : Form
    {
        public int kullaniciId;
        public string kullaniciAdi;

        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = "Hoş geldin, " + kullaniciAdi;

            lblHosgeldin.Left = (this.ClientSize.Width - lblHosgeldin.Width) / 2;

            picOyuncu.Image = GirisForm.ResimYukle("oyuncu.png");
            picGolge.Image = GirisForm.ResimYukle("golge.png");
            picAltin.Image = GirisForm.ResimYukle("altin.png");

            cmbHiz.SelectedIndex = 1;
        }

        private void menuYeniOyun_Click(object sender, EventArgs e)
        {
            OyunForm oyunForm = new OyunForm();
            oyunForm.kullaniciId = kullaniciId;
            oyunForm.kullaniciAdi = kullaniciAdi;

            int[] hizlar = { 8, 12, 16 };
            oyunForm.hiz = hizlar[cmbHiz.SelectedIndex];
            oyunForm.alanlariGoster = chkAlanlar.Checked;

            oyunForm.ShowDialog();
        }

        private void menuSonOyunuIzle_Click(object sender, EventArgs e)
        {
            if (!File.Exists(OyunForm.TekrarDosyasi(kullaniciId)))
            {
                MessageBox.Show("Henüz izlenecek bir oyun yok. Önce bir oyun oyna.");
                return;
            }

            TekrarForm tekrarForm = new TekrarForm();
            tekrarForm.kullaniciId = kullaniciId;
            tekrarForm.ShowDialog();
        }

        private void menuSkorlar_Click(object sender, EventArgs e)
        {
            SonucForm sonucForm = new SonucForm();
            sonucForm.kullaniciId = kullaniciId;
            sonucForm.ShowDialog();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
