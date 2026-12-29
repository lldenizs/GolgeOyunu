using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class TekrarForm : Form
    {
        public int kullaniciId;

        List<Point> oyuncuKonumlari = new List<Point>();
        List<Point> altinKonumlari = new List<Point>();
        List<int> seviyeler = new List<int>();

        List<PictureBox> golgeler = new List<PictureBox>();
        Image golgeResmi;
        Image solukGolgeResmi;

        int sira = 0;

        int seviyeBaslangici = 0;

        int hizCarpani = 1;

        public TekrarForm()
        {
            InitializeComponent();
        }

        private void TekrarForm_Load(object sender, EventArgs e)
        {
            picOyuncu.Image = GirisForm.ResimYukle("oyuncu.png");
            picAltin.Image = GirisForm.ResimYukle("altin.png");
            golgeResmi = GirisForm.ResimYukle("golge.png");
            solukGolgeResmi = GirisForm.ResimYukle("golge_soluk.png");

            GolgeleriOlustur();

            if (DosyayiOku())
            {
                BastanBaslat();
            }
            else
            {
                lblDurum.Text = "Kayıt okunamadı";
                btnBastan.Enabled = false;
                btnHiz.Enabled = false;
            }
        }

        private bool DosyayiOku()
        {
            try
            {
                string[] satirlar = File.ReadAllLines(OyunForm.TekrarDosyasi(kullaniciId));

                foreach (string satir in satirlar)
                {
                    string[] parcalar = satir.Split(';');
                    oyuncuKonumlari.Add(new Point(int.Parse(parcalar[0]), int.Parse(parcalar[1])));
                    seviyeler.Add(int.Parse(parcalar[2]));
                    altinKonumlari.Add(new Point(int.Parse(parcalar[3]), int.Parse(parcalar[4])));
                }

                return oyuncuKonumlari.Count > 0;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Tekrar dosyası okunamadı: " + hata.Message);
                return false;
            }
        }

        private void GolgeleriOlustur()
        {
            for (int i = 0; i < 5; i++)
            {
                PictureBox golge = new PictureBox();
                golge.SizeMode = PictureBoxSizeMode.Zoom;
                golge.BackColor = Color.Transparent;
                golge.Size = picOyuncu.Size;
                golge.Visible = false;

                golgeler.Add(golge);
                this.Controls.Add(golge);
            }
        }

        private void BastanBaslat()
        {
            sira = 0;
            seviyeBaslangici = 0;
            KaydiGoster();
            tmrTekrar.Start();
        }

        private void tmrTekrar_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < hizCarpani; i++)
            {
                if (sira >= oyuncuKonumlari.Count - 1)
                {
                    tmrTekrar.Stop();
                    lblDurum.Text = "Tekrar bitti";
                    return;
                }

                sira++;

                if (seviyeler[sira] != seviyeler[sira - 1])
                {
                    seviyeBaslangici = sira;
                }

                KaydiGoster();
            }
        }

        private void KaydiGoster()
        {
            picOyuncu.Location = oyuncuKonumlari[sira];
            picAltin.Location = altinKonumlari[sira];
            lblDurum.Text = "Seviye: " + seviyeler[sira] + "    Kayıt: " + (sira + 1) + " / " + oyuncuKonumlari.Count;

            int golgeSayisi = 1;
            if (seviyeler[sira] == 2) golgeSayisi = 5;

            int kayitSayisi = sira + 1 - seviyeBaslangici;

            for (int i = 0; i < golgeler.Count; i++)
            {
                int gecikme = (i + 1) * OyunForm.golgeGecikmesi;

                if (i < golgeSayisi && kayitSayisi >= gecikme)
                {
                    golgeler[i].Location = oyuncuKonumlari[sira + 1 - gecikme];

                    if (kayitSayisi < gecikme + OyunForm.zararsizKayit)
                    {
                        golgeler[i].Image = solukGolgeResmi;
                    }
                    else
                    {
                        golgeler[i].Image = golgeResmi;
                    }

                    golgeler[i].Visible = true;
                }
                else
                {
                    golgeler[i].Visible = false;
                }
            }
        }

        private void btnBastan_Click(object sender, EventArgs e)
        {
            BastanBaslat();
        }

        private void btnHiz_Click(object sender, EventArgs e)
        {
            if (hizCarpani == 1)
            {
                hizCarpani = 2;
                btnHiz.Text = "Hız: 2x";
            }
            else
            {
                hizCarpani = 1;
                btnHiz.Text = "Hız: 1x";
            }
        }

        private void TekrarForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrTekrar.Stop();
        }
    }
}
