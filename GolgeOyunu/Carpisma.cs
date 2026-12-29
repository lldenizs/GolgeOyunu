using System.Drawing;
using System.Windows.Forms;

namespace GolgeOyunu
{
    // Çarpışma tespiti (collision detection) burada yapılır
    public static class Carpisma
    {
        // Yuvarlak nesneler için: oyuncu, gölge ve altın
        // İki dairenin merkezleri arasındaki mesafe, yarıçaplar toplamından
        // küçükse daireler birbirine değiyor demektir.
        // pay: resmin kenarındaki boşluk kadar yarıçaptan düşülen piksel
        public static bool DaireDegdiMi(PictureBox a, PictureBox b, int pay)
        {
            // Dairelerin yarıçapları
            double yaricapA = a.Width / 2.0 - pay;
            double yaricapB = b.Width / 2.0 - pay;

            // Merkezler arasındaki yatay ve dikey fark
            double farkX = (a.Left + a.Width / 2.0) - (b.Left + b.Width / 2.0);
            double farkY = (a.Top + a.Height / 2.0) - (b.Top + b.Height / 2.0);

            // Pisagor: mesafe² = farkX² + farkY²  (karekök almaya gerek kalmaz)
            double mesafeKare = farkX * farkX + farkY * farkY;
            double toplam = yaricapA + yaricapB;

            return mesafeKare < toplam * toplam;
        }

        // Köşeli nesneler için: verilen alan duvarlardan birine giriyor mu?
        // Giriyorsa o duvarı, girmiyorsa null döndürür
        public static PictureBox DuvarBul(Rectangle alan, PictureBox[] duvarlar)
        {
            foreach (PictureBox duvar in duvarlar)
            {
                if (alan.IntersectsWith(duvar.Bounds))
                {
                    return duvar;
                }
            }

            return null;
        }
    }
}
