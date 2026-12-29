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
        // menu acılmadan deger atanır
        public int kullaniciId;
        public string kullaniciAdi;

        // Oyun bilgileri
        int puan = 0;
        int seviye = 1;
        int sure = 0;

        // Oyuncunun her Tick'te kaç piksel gideceği (menüdeki ComboBox'tan gelir)
        public int hiz = 12;

        // Çarpışma daireleri ekranda çizilsin mi? (menüdeki CheckBox'tan gelir)
        public bool alanlariGoster = false;

        // Oyun alanı kaç kat büyütüldü? (normal pencerede 1)
        float oran = 1;

        // Oyun alanının ve içindeki kontrollerin normal penceredeki boyutları
        Size normalAlan;
        Dictionary<Control, Rectangle> normalBoyutlar = new Dictionary<Control, Rectangle>();

        // Oyun alanının üst sınırı (değeri Load'da üst çubuğa göre verilir)
        int ustSinir = 0;

        // Hangi ok tuşları şu an basılı?
        bool solBasili = false;
        bool sagBasili = false;
        bool yukariBasili = false;
        bool asagiBasili = false;

        // Oyuncunun her Tick'teki konumu buraya kaydedilir
        List<Point> hareketler = new List<Point>();

        // Tekrar dosyasına yazılacak satırlar: x;y;seviye;altınX;altınY
        List<string> tekrarSatirlari = new List<string>();

        // Ekrandaki gölgeler
        List<PictureBox> golgeler = new List<PictureBox>();

        // 1. gölgenin kaç kayıt geriden geleceği (10 saniye)
        // Timer 50 ms'ye ayarlı ama Windows'ta yaklaşık 64 ms'de bir çalışıyor:
        // 10 saniye / 0,064 = yaklaşık 156 kayıt
        // (const: değeri değişmez, TekrarForm da aynı değeri kullanır)
        public const int golgeGecikmesi = 156;

        // Yeni çıkan gölge ilk 16 kayıt (yaklaşık 1 saniye) soluk ve zararsızdır
        public const int zararsizKayit = 16;

        // Resimlerin kenarı boş olduğu için çarpışma dairesi bu kadar piksel küçültülür
        int kenarPayi = 3;

        // Oyun alanındaki duvarlar
        PictureBox[] duvarlar;

        // Oyun kurallara göre bitti mi? (X ile kapatmadan ayırmak için)
        bool oyunBitti = false;

        // Oyun şu an duraklatılmış mı?
        bool oyunDuraklatildi = false;

        // Gölge resimleri
        Image golgeResmi;
        Image solukGolgeResmi;

        // Seviye başladığında listede kaç kayıt vardı?
        int seviyeBaslangici = 0;

        // Bu seviyede geçen süre (saniye)
        int seviyeSuresi = 0;

        // Seviyelerin kaç saniye sürdüğü
        int seviye1Suresi = 30;
        int seviye2Suresi = 60;

        // Altının rastgele konumu için
        Random rastgele = new Random();

        public OyunForm()
        {
            InitializeComponent();
        }

        // Form açılınca oyunu başlat
        private void OyunForm_Load(object sender, EventArgs e)
        {
            // Büyütünce hesap yapabilmek için normal boyutları sakla
            normalAlan = pnlAlan.Size;
            foreach (Control kontrol in pnlAlan.Controls)
            {
                normalBoyutlar.Add(kontrol, kontrol.Bounds);
            }

            // Oyun alanı, süre çubuğunun hemen altından başlar
            ustSinir = pbSure.Bottom;

            // Tasarım ekranındaki duvarları tek dizide topla
            duvarlar = new PictureBox[] { picDuvarSol, picDuvarSag, picDuvarUst, picDuvarAlt };

            // Karakter resimlerini yükle
            picOyuncu.Image = GirisForm.ResimYukle("oyuncu.png");
            picAltin.Image = GirisForm.ResimYukle("altin.png");
            golgeResmi = GirisForm.ResimYukle("golge.png");
            solukGolgeResmi = GirisForm.ResimYukle("golge_soluk.png");

            BilgileriYaz();
            AltiniTasi();

            // Seviye 1'de tek gölge var
            GolgeleriOlustur(1);

            tmrHareket.Start();
            tmrSure.Start();
        }

        // Sağ üstteki büyütme ikonuna basılınca veya pencere eski haline dönünce çalışır
        private void OyunForm_Resize(object sender, EventArgs e)
        {
            // Form henüz açılmadıysa veya simge durumuna küçüldüyse bir şey yapma
            if (normalBoyutlar.Count == 0 || this.WindowState == FormWindowState.Minimized) return;

            // En ve boydan hangisi önce doluyorsa o kadar büyüt, şekil bozulmasın
            float eskiOran = oran;
            oran = Math.Min(this.ClientSize.Width / (float)normalAlan.Width,
                            this.ClientSize.Height / (float)normalAlan.Height);
            float kat = oran / eskiOran;

            // Hareket eden nesnelerin yeni yerlerini hesapla
            Point oyuncuYeri = KonumuBuyut(picOyuncu.Location, kat);
            Point altinYeri = KonumuBuyut(picAltin.Location, kat);

            // Bütün kontrolleri ve yazılarını yeni orana göre ayarla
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

            // Kaydedilmiş eski konumlar da büyümeli, yoksa gölge yanlış yerden gelir
            for (int i = 0; i < hareketler.Count; i++)
            {
                hareketler[i] = KonumuBuyut(hareketler[i], kat);
            }

            // Oyun alanını pencerenin ortasına koy
            pnlAlan.Size = new Size(Buyut(normalAlan.Width), Buyut(normalAlan.Height));
            pnlAlan.Left = (this.ClientSize.Width - pnlAlan.Width) / 2;
            pnlAlan.Top = (this.ClientSize.Height - pnlAlan.Height) / 2;
            ustSinir = pbSure.Bottom;

            DuvardanCikar();
        }

        // Normal penceredeki bir sayıyı (hız, genişlik gibi) şu anki orana göre büyütür
        private int Buyut(int deger)
        {
            return (int)Math.Round(deger * oran);
        }

        // Bir konumu verilen kat kadar büyütür veya küçültür
        private Point KonumuBuyut(Point konum, float kat)
        {
            return new Point((int)Math.Round(konum.X * kat), (int)Math.Round(konum.Y * kat));
        }

        // Büyütürken yuvarlama yüzünden oyuncu duvara 1-2 piksel girdiyse dışarı iter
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
        // Puan, seviye ve süre yazılarını günceller
        private void BilgileriYaz()
        {
            lblPuan.Text = "Puan: " + puan;
            lblSeviye.Text = "Seviye: " + seviye;

            // Süreyi "geçen / hedef" şeklinde göster
            int hedefSure = seviye1Suresi;
            if (seviye == 2) hedefSure = seviye2Suresi;
            lblSure.Text = "Süre: " + seviyeSuresi + " / " + hedefSure;

            // Süre çubuğu seviyenin ne kadarının bittiğini gösterir
            pbSure.Maximum = hedefSure;
            pbSure.Value = Math.Min(seviyeSuresi, hedefSure);
        }

        // Ok tuşuna basılınca ilgili değişkeni true yap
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

        // Ok tuşu bırakılınca ilgili değişkeni false yap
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

        // Hareket Timer'ı (50 ms): oyunun ana döngüsü
        private void tmrHareket_Tick(object sender, EventArgs e)
        {
            OyuncuyuHareketEttir();

            // Oyuncunun şu anki konumunu listeye kaydet
            hareketler.Add(picOyuncu.Location);

            // Aynı anı "Son Oyunu İzle" için satır olarak da sakla
            // (tekrar ekranı normal boyutta olduğu için konumlar orana bölünür)
            tekrarSatirlari.Add(NormalBoyut(picOyuncu.Left) + ";" + NormalBoyut(picOyuncu.Top) + ";" + seviye + ";" +
                                NormalBoyut(picAltin.Left) + ";" + NormalBoyut(picAltin.Top));

            GolgeleriGuncelle();

            // Gölgeye değdiyse oyunu bitir
            if (GolgeyeDegdiMi())
            {
                OyunuBitir("Gölgeye yakalandın!");
                return;
            }

            AltinKontrol();
        }

        // Büyütülmüş penceredeki bir konumu normal penceredeki karşılığına çevirir
        private int NormalBoyut(int konum)
        {
            return (int)Math.Round(konum / oran);
        }

        // İstenen sayıda gölge oluşturur (hepsi başta görünmez)
        private void GolgeleriOlustur(int adet)
        {
            // Önceki seviyenin gölgelerini formdan kaldır
            foreach (PictureBox eskiGolge in golgeler)
            {
                pnlAlan.Controls.Remove(eskiGolge);
            }
            golgeler.Clear();

            // Yeni gölgeleri oluşturup listeye ve forma ekle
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

        // Gölgeleri oyuncunun eski konumlarına taşır
        private void GolgeleriGuncelle()
        {
            // Bu seviyede kaç kayıt yapıldı?
            int kayitSayisi = hareketler.Count - seviyeBaslangici;

            for (int i = 0; i < golgeler.Count; i++)
            {
                // 1. gölge 10, 2. gölge 20, 3. gölge 30 saniye geriden gelir
                int gecikme = (i + 1) * golgeGecikmesi;

                // Yeterince kayıt varsa gölgeyi göster, yoksa gizli kalır
                if (kayitSayisi >= gecikme)
                {
                    golgeler[i].Location = hareketler[hareketler.Count - gecikme];
                    golgeler[i].Visible = true;
                }

                // Zararsız süre bitince koyu resme geç
                if (kayitSayisi == gecikme + zararsizKayit)
                {
                    golgeler[i].Image = golgeResmi;
                }
            }
        }

        // Oyuncu tehlikeli gölgelerden birine değiyor mu?
        private bool GolgeyeDegdiMi()
        {
            int kayitSayisi = hareketler.Count - seviyeBaslangici;

            for (int i = 0; i < golgeler.Count; i++)
            {
                // Soluk (yeni çıkmış) gölge henüz zararsızdır
                int gecikme = (i + 1) * golgeGecikmesi;
                bool tehlikeli = kayitSayisi >= gecikme + zararsizKayit;

                if (tehlikeli && Carpisma.DaireDegdiMi(picOyuncu, golgeler[i], Buyut(kenarPayi)))
                {
                    return true;
                }
            }

            return false;
        }

        // Seviye 2'yi başlatır
        private void Seviye2yeGec()
        {
            seviye = 2;
            seviyeSuresi = 0;

            // Gölgeler bu andan sonraki hareketleri takip etsin
            seviyeBaslangici = hareketler.Count;

            // 60 saniyede 10 saniyede bir yeni gölge: 10, 20, 30, 40 ve 50. saniyeler
            GolgeleriOlustur(5);
            BilgileriYaz();
        }

        // Bu oyunun skorunu veritabanına ekler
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

        // Her kullanıcının son oyunu ayrı dosyada durur (örnek: tekrar_1.txt)
        public static string TekrarDosyasi(int kullaniciId)
        {
            return "tekrar_" + kullaniciId + ".txt";
        }

        // Oyunun kaydını tekrar dosyasına yazar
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

        // Oyunu durdurur, kaydeder ve sonuç ekranını açar
        private void OyunuBitir(string mesaj)
        {
            oyunBitti = true;
            tmrHareket.Stop();
            tmrSure.Stop();

            SkoruKaydet();
            HareketleriDosyayaYaz();

            MessageBox.Show(mesaj);

            // Sonuç formuna bilgileri aktar ve aç
            SonucForm sonucForm = new SonucForm();
            sonucForm.kullaniciId = kullaniciId;
            sonucForm.puan = puan;
            sonucForm.seviye = seviye;
            sonucForm.sure = sure;
            sonucForm.ShowDialog();

            // Sonuç ekranı kapanınca menüye dön
            this.Close();
        }

        // Basılı tuşlara göre oyuncunun yerini değiştirir
        private void OyuncuyuHareketEttir()
        {
            int yeniX = picOyuncu.Left;
            int yeniY = picOyuncu.Top;

            // Pencere büyütüldüyse adım da aynı oranda büyür
            int adim = Buyut(hiz);

            if (solBasili) yeniX -= adim;
            if (sagBasili) yeniX += adim;
            if (yukariBasili) yeniY -= adim;
            if (asagiBasili) yeniY += adim;

            // Oyuncunun gidebileceği en sağ ve en alt nokta
            int enSag = pnlAlan.ClientSize.Width - picOyuncu.Width;
            int enAlt = pnlAlan.ClientSize.Height - picOyuncu.Height;

            // Oyun alanının dışına çıkmasını engelle
            if (yeniX < 0) yeniX = 0;
            if (yeniX > enSag) yeniX = enSag;
            if (yeniY < ustSinir) yeniY = ustSinir;
            if (yeniY > enAlt) yeniY = enAlt;

            // Önce sadece yatay hareketi dene: duvara giriyorsa duvarın kenarında dur
            Rectangle alan = new Rectangle(yeniX, picOyuncu.Top, picOyuncu.Width, picOyuncu.Height);
            PictureBox duvar = Carpisma.DuvarBul(alan, duvarlar);
            if (duvar != null)
            {
                if (yeniX > picOyuncu.Left) yeniX = duvar.Left - picOyuncu.Width;
                else yeniX = duvar.Right;
            }
            picOyuncu.Left = yeniX;

            // Sonra dikey hareketi dene. Eksenler ayrı olduğu için
            // çapraz giderken oyuncu duvara takılmaz, duvar boyunca kayar
            alan = new Rectangle(picOyuncu.Left, yeniY, picOyuncu.Width, picOyuncu.Height);
            duvar = Carpisma.DuvarBul(alan, duvarlar);
            if (duvar != null)
            {
                if (yeniY > picOyuncu.Top) yeniY = duvar.Top - picOyuncu.Height;
                else yeniY = duvar.Bottom;
            }
            picOyuncu.Top = yeniY;
        }

        // Oyuncu ve gölgelerin çarpışma dairesini çizer (menüde seçildiyse)
        private void Karakter_Paint(object sender, PaintEventArgs e)
        {
            if (!alanlariGoster) return;

            PictureBox karakter = (PictureBox)sender;
            int pay = Buyut(kenarPayi);
            int cap = karakter.Width - 2 * pay;
            e.Graphics.DrawEllipse(Pens.Red, pay, pay, cap - 1, cap - 1);
        }

        // Oyuncu altına değdiyse puan ver ve altını taşı
        private void AltinKontrol()
        {
            if (Carpisma.DaireDegdiMi(picOyuncu, picAltin, 0))
            {
                puan += 10;
                AltiniTasi();
                BilgileriYaz();
            }
        }

        // Altını oyun alanında rastgele bir yere koyar
        private void AltiniTasi()
        {
            picAltin.Left = rastgele.Next(0, pnlAlan.ClientSize.Width - picAltin.Width);
            picAltin.Top = rastgele.Next(ustSinir, pnlAlan.ClientSize.Height - picAltin.Height);

            // Altın oyuncunun, bir gölgenin veya bir duvarın üstüne denk geldiyse yeni yer seç
            while (AltinUstUsteMi())
            {
                picAltin.Left = rastgele.Next(0, pnlAlan.ClientSize.Width - picAltin.Width);
                picAltin.Top = rastgele.Next(ustSinir, pnlAlan.ClientSize.Height - picAltin.Height);
            }
        }

        // Altın; oyuncunun, bir duvarın veya görünen bir gölgenin üstünde mi?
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

        // Süre Timer'ı (1000 ms): süreyi ve puanı artır, seviye bitti mi bak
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

        // Başka pencereye geçilince tuşlar basılı kalmasın
        private void OyunForm_Deactivate(object sender, EventArgs e)
        {
            solBasili = false;
            sagBasili = false;
            yukariBasili = false;
            asagiBasili = false;
        }

        // Form kapanırken Timer'ları durdur, oyun bitmediyse emin misin diye sor
        private void OyunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrHareket.Stop();
            tmrSure.Stop();

            if (!oyunBitti)
            {
                DialogResult cevap = MessageBox.Show("Oyundan çıkılsın mı? Bu oyunun skoru kaydedilmez.",
                                                     "Gölge", MessageBoxButtons.YesNo);

                // Hayır denirse kapatmayı iptal et ve oyuna devam et
                if (cevap == DialogResult.No)
                {
                    e.Cancel = true;

                    // Oyun zaten duraklatılmışsa duraklatılmış kalsın
                    if (!oyunDuraklatildi)
                    {
                        tmrHareket.Start();
                        tmrSure.Start();
                    }
                }
            }
        }

        // Durdur / Devam Et butonu (buton seçili olduğu için Boşluk tuşu da çalıştırır)
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (!oyunDuraklatildi)
            {
                // Timer'lar durunca oyuncu, gölgeler ve süre birlikte durur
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

        // Normalde ok tuşlarını seçili buton yakalar ve formun KeyDown olayı çalışmaz.
        // IsInputKey = true deyince tuş, buton yerine oyunun KeyDown olayına ulaşır.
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
