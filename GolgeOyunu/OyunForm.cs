using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public partial class OyunForm : Form
    {
        public int kullaniciId;
        public string kullaniciAdi;

        int puan = 0;
        int seviye = 1;
        int sure = 0;

        public int hiz = 12;

        public bool alanlariGoster = false;

        float oran = 1;

        Size normalAlan;
        Dictionary<Control, Rectangle> normalBoyutlar = new Dictionary<Control, Rectangle>();

        int ustSinir = 0;

        bool solBasili = false;
        bool sagBasili = false;
        bool yukariBasili = false;
        bool asagiBasili = false;

        List<Point> hareketler = new List<Point>();

        List<string> tekrarSatirlari = new List<string>();

        List<PictureBox> golgeler = new List<PictureBox>();

        public const int golgeGecikmesi = 156;

        public const int zararsizKayit = 16;

        int kenarPayi = 3;

        PictureBox[] duvarlar;

        bool oyunBitti = false;

        bool oyunDuraklatildi = false;

        Image golgeResmi;
        Image solukGolgeResmi;

        int seviyeBaslangici = 0;

        int seviyeSuresi = 0;

        int seviye1Suresi = 30;
        int seviye2Suresi = 60;

        Random rastgele = new Random();

        public OyunForm()
        {
            InitializeComponent();
        }

        private void OyunForm_Load(object sender, EventArgs e)
        {
            normalAlan = pnlAlan.Size;
            foreach (Control kontrol in pnlAlan.Controls)
            {
                normalBoyutlar.Add(kontrol, kontrol.Bounds);
            }

            ustSinir = pbSure.Bottom;

            duvarlar = new PictureBox[] { picDuvarSol, picDuvarSag, picDuvarUst, picDuvarAlt };

            picOyuncu.Image = GirisForm.ResimYukle("oyuncu.png");
            picAltin.Image = GirisForm.ResimYukle("altin.png");
            golgeResmi = GirisForm.ResimYukle("golge.png");
            solukGolgeResmi = GirisForm.ResimYukle("golge_soluk.png");

            BilgileriYaz();
            AltiniTasi();

            GolgeleriOlustur(1);

            tmrHareket.Start();
            tmrSure.Start();
        }

        private void OyunForm_Resize(object sender, EventArgs e)
        {
            if (normalBoyutlar.Count == 0 || this.WindowState == FormWindowState.Minimized) return;

            float eskiOran = oran;
            oran = Math.Min(this.ClientSize.Width / (float)normalAlan.Width,
                            this.ClientSize.Height / (float)normalAlan.Height);
            float kat = oran / eskiOran;

            Point oyuncuYeri = KonumuBuyut(picOyuncu.Location, kat);
            Point altinYeri = KonumuBuyut(picAltin.Location, kat);

            foreach (Control kontrol in normalBoyutlar.Keys)
            {
                Rectangle normal = normalBoyutlar[kontrol];
                kontrol.Bounds = new Rectangle(Buyut(normal.Left), Buyut(normal.Top),
                                               Buyut(normal.Width), Buyut(normal.Height));
                kontrol.Font = new Font(kontrol.Font.FontFamily, kontrol.Font.Size * kat, kontrol.Font.Style);
            }

            picOyuncu.Location = oyuncuYeri;
            picAltin.Location = altinYeri;

            foreach (PictureBox golge in golgeler)
            {
                golge.Size = picOyuncu.Size;
                golge.Location = KonumuBuyut(golge.Location, kat);
            }

            for (int i = 0; i < hareketler.Count; i++)
            {
                hareketler[i] = KonumuBuyut(hareketler[i], kat);
            }

            pnlAlan.Size = new Size(Buyut(normalAlan.Width), Buyut(normalAlan.Height));
            pnlAlan.Left = (this.ClientSize.Width - pnlAlan.Width) / 2;
            pnlAlan.Top = (this.ClientSize.Height - pnlAlan.Height) / 2;
            ustSinir = pbSure.Bottom;

            DuvardanCikar();
        }

        private int Buyut(int deger)
        {
            return (int)Math.Round(deger * oran);
        }

        private Point KonumuBuyut(Point konum, float kat)
        {
            return new Point((int)Math.Round(konum.X * kat), (int)Math.Round(konum.Y * kat));
        }

        private void DuvardanCikar()
        {
            foreach (PictureBox duvar in duvarlar)
            {
                Rectangle kesisim = Rectangle.Intersect(picOyuncu.Bounds, duvar.Bounds);
                if (kesisim.IsEmpty) continue;

                if (kesisim.Width < kesisim.Height)
                {
                    if (picOyuncu.Left < duvar.Left) picOyuncu.Left -= kesisim.Width;
                    else picOyuncu.Left += kesisim.Width;
                }
                else
                {
                    if (picOyuncu.Top < duvar.Top) picOyuncu.Top -= kesisim.Height;
                    else picOyuncu.Top += kesisim.Height;
                }
            }
        }

        private void BilgileriYaz()
        {
            lblPuan.Text = "Puan: " + puan;
            lblSeviye.Text = "Seviye: " + seviye;

            int hedefSure = seviye1Suresi;
            if (seviye == 2) hedefSure = seviye2Suresi;
            lblSure.Text = "Süre: " + seviyeSuresi + " / " + hedefSure;

            pbSure.Maximum = hedefSure;
            pbSure.Value = Math.Min(seviyeSuresi, hedefSure);
        }

        private void OyunForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    solBasili = true;
                    break;
                case Keys.Right:
                    sagBasili = true;
                    break;
                case Keys.Up:
                    yukariBasili = true;
                    break;
                case Keys.Down:
                    asagiBasili = true;
                    break;
            }
        }

        private void OyunForm_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    solBasili = false;
                    break;
                case Keys.Right:
                    sagBasili = false;
                    break;
                case Keys.Up:
                    yukariBasili = false;
                    break;
                case Keys.Down:
                    asagiBasili = false;
                    break;
            }
        }

        private void tmrHareket_Tick(object sender, EventArgs e)
        {
            OyuncuyuHareketEttir();

            hareketler.Add(picOyuncu.Location);

            tekrarSatirlari.Add(NormalBoyut(picOyuncu.Left) + ";" + NormalBoyut(picOyuncu.Top) + ";" + seviye + ";" +
                                NormalBoyut(picAltin.Left) + ";" + NormalBoyut(picAltin.Top));

            GolgeleriGuncelle();

            if (GolgeyeDegdiMi())
            {
                OyunuBitir("Gölgeye yakalandın!");
                return;
            }

            AltinKontrol();
        }

        private int NormalBoyut(int konum)
        {
            return (int)Math.Round(konum / oran);
        }

        private void GolgeleriOlustur(int adet)
        {
            foreach (PictureBox eskiGolge in golgeler)
            {
                pnlAlan.Controls.Remove(eskiGolge);
            }
            golgeler.Clear();

            for (int i = 0; i < adet; i++)
            {
                PictureBox golge = new PictureBox();
                golge.Image = solukGolgeResmi;
                golge.SizeMode = PictureBoxSizeMode.Zoom;
                golge.BackColor = Color.Transparent;
                golge.Size = picOyuncu.Size;
                golge.Visible = false;
                golge.Paint += Karakter_Paint;

                golgeler.Add(golge);
                pnlAlan.Controls.Add(golge);
            }
        }

        private void GolgeleriGuncelle()
        {
            int kayitSayisi = hareketler.Count - seviyeBaslangici;

            for (int i = 0; i < golgeler.Count; i++)
            {
                int gecikme = (i + 1) * golgeGecikmesi;

                if (kayitSayisi >= gecikme)
                {
                    golgeler[i].Location = hareketler[hareketler.Count - gecikme];
                    golgeler[i].Visible = true;
                }

                if (kayitSayisi == gecikme + zararsizKayit)
                {
                    golgeler[i].Image = golgeResmi;
                }
            }
        }

        private bool GolgeyeDegdiMi()
        {
            int kayitSayisi = hareketler.Count - seviyeBaslangici;

            for (int i = 0; i < golgeler.Count; i++)
            {
                int gecikme = (i + 1) * golgeGecikmesi;
                bool tehlikeli = kayitSayisi >= gecikme + zararsizKayit;

                if (tehlikeli && Carpisma.DaireDegdiMi(picOyuncu, golgeler[i], Buyut(kenarPayi)))
                {
                    return true;
                }
            }

            return false;
        }

        private void Seviye2yeGec()
        {
            seviye = 2;
            seviyeSuresi = 0;

            seviyeBaslangici = hareketler.Count;

            GolgeleriOlustur(5);
            BilgileriYaz();
        }

        private void SkoruKaydet()
        {
            try
            {
                using (SQLiteConnection con = GirisForm.getConnection())
                {
                    con.Open();

                    SQLiteCommand komut = new SQLiteCommand(con);
                    komut.CommandText = "INSERT INTO skorlar (kullanici_id, puan, seviye, sure, tarih) " +
                                        "VALUES (@kullaniciId, @puan, @seviye, @sure, @tarih)";
                    komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@seviye", seviye);
                    komut.Parameters.AddWithValue("@sure", sure);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    komut.ExecuteNonQuery();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Skor kaydedilemedi: " + hata.Message);
            }
        }

        public static string TekrarDosyasi(int kullaniciId)
        {
            return "tekrar_" + kullaniciId + ".txt";
        }

        private void HareketleriDosyayaYaz()
        {
            try
            {
                File.WriteAllLines(TekrarDosyasi(kullaniciId), tekrarSatirlari);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hareketler dosyaya yazılamadı: " + hata.Message);
            }
        }

        private void OyunuBitir(string mesaj)
        {
            oyunBitti = true;
            tmrHareket.Stop();
            tmrSure.Stop();

            SkoruKaydet();
            HareketleriDosyayaYaz();

            MessageBox.Show(mesaj);

            SonucForm sonucForm = new SonucForm();
            sonucForm.kullaniciId = kullaniciId;
            sonucForm.puan = puan;
            sonucForm.seviye = seviye;
            sonucForm.sure = sure;
            sonucForm.ShowDialog();

            this.Close();
        }

        private void OyuncuyuHareketEttir()
        {
            int yeniX = picOyuncu.Left;
            int yeniY = picOyuncu.Top;

            int adim = Buyut(hiz);

            if (solBasili) yeniX -= adim;
            if (sagBasili) yeniX += adim;
            if (yukariBasili) yeniY -= adim;
            if (asagiBasili) yeniY += adim;

            int enSag = pnlAlan.ClientSize.Width - picOyuncu.Width;
            int enAlt = pnlAlan.ClientSize.Height - picOyuncu.Height;

            if (yeniX < 0) yeniX = 0;
            if (yeniX > enSag) yeniX = enSag;
            if (yeniY < ustSinir) yeniY = ustSinir;
            if (yeniY > enAlt) yeniY = enAlt;

            Rectangle alan = new Rectangle(yeniX, picOyuncu.Top, picOyuncu.Width, picOyuncu.Height);
            PictureBox duvar = Carpisma.DuvarBul(alan, duvarlar);
            if (duvar != null)
            {
                if (yeniX > picOyuncu.Left) yeniX = duvar.Left - picOyuncu.Width;
                else yeniX = duvar.Right;
            }
            picOyuncu.Left = yeniX;

            alan = new Rectangle(picOyuncu.Left, yeniY, picOyuncu.Width, picOyuncu.Height);
            duvar = Carpisma.DuvarBul(alan, duvarlar);
            if (duvar != null)
            {
                if (yeniY > picOyuncu.Top) yeniY = duvar.Top - picOyuncu.Height;
                else yeniY = duvar.Bottom;
            }
            picOyuncu.Top = yeniY;
        }

        private void Karakter_Paint(object sender, PaintEventArgs e)
        {
            if (!alanlariGoster) return;

            PictureBox karakter = (PictureBox)sender;
            int pay = Buyut(kenarPayi);
            int cap = karakter.Width - 2 * pay;
            e.Graphics.DrawEllipse(Pens.Red, pay, pay, cap - 1, cap - 1);
        }

        private void AltinKontrol()
        {
            if (Carpisma.DaireDegdiMi(picOyuncu, picAltin, 0))
            {
                puan += 10;
                AltiniTasi();
                BilgileriYaz();
            }
        }

        private void AltiniTasi()
        {
            picAltin.Left = rastgele.Next(0, pnlAlan.ClientSize.Width - picAltin.Width);
            picAltin.Top = rastgele.Next(ustSinir, pnlAlan.ClientSize.Height - picAltin.Height);

            while (AltinUstUsteMi())
            {
                picAltin.Left = rastgele.Next(0, pnlAlan.ClientSize.Width - picAltin.Width);
                picAltin.Top = rastgele.Next(ustSinir, pnlAlan.ClientSize.Height - picAltin.Height);
            }
        }

        private bool AltinUstUsteMi()
        {
            if (picAltin.Bounds.IntersectsWith(picOyuncu.Bounds))
            {
                return true;
            }

            if (Carpisma.DuvarBul(picAltin.Bounds, duvarlar) != null)
            {
                return true;
            }

            foreach (PictureBox golge in golgeler)
            {
                if (golge.Visible && picAltin.Bounds.IntersectsWith(golge.Bounds))
                {
                    return true;
                }
            }

            return false;
        }

        private void tmrSure_Tick(object sender, EventArgs e)
        {
            sure++;
            seviyeSuresi++;
            puan++;
            BilgileriYaz();

            if (seviye == 1 && seviyeSuresi >= seviye1Suresi)
            {
                Seviye2yeGec();
            }
            else if (seviye == 2 && seviyeSuresi >= seviye2Suresi)
            {
                OyunuBitir("Tebrikler, süre doldu ve hayatta kaldın!");
            }
        }

        private void OyunForm_Deactivate(object sender, EventArgs e)
        {
            solBasili = false;
            sagBasili = false;
            yukariBasili = false;
            asagiBasili = false;
        }

        private void OyunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrHareket.Stop();
            tmrSure.Stop();

            if (!oyunBitti)
            {
                DialogResult cevap = MessageBox.Show("Oyundan çıkılsın mı? Bu oyunun skoru kaydedilmez.",
                                                     "Gölge", MessageBoxButtons.YesNo);

                if (cevap == DialogResult.No)
                {
                    e.Cancel = true;

                    if (!oyunDuraklatildi)
                    {
                        tmrHareket.Start();
                        tmrSure.Start();
                    }
                }
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (!oyunDuraklatildi)
            {
                oyunDuraklatildi = true;
                tmrHareket.Stop();
                tmrSure.Stop();
                btnDurdur.Text = "Devam Et";
                lblDuraklatildi.Visible = true;
            }
            else
            {
                oyunDuraklatildi = false;
                tmrHareket.Start();
                tmrSure.Start();
                btnDurdur.Text = "Durdur";
                lblDuraklatildi.Visible = false;
            }
        }

        private void btnDurdur_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right ||
                e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.IsInputKey = true;
            }
        }
    }
}
