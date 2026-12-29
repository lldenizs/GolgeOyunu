using System.Drawing;
using System.Windows.Forms;

namespace GolgeOyunu
{
    public static class Carpisma
    {
        public static bool DaireDegdiMi(PictureBox a, PictureBox b, int pay)
        {
            double yaricapA = a.Width / 2.0 - pay;
            double yaricapB = b.Width / 2.0 - pay;

            double farkX = (a.Left + a.Width / 2.0) - (b.Left + b.Width / 2.0);
            double farkY = (a.Top + a.Height / 2.0) - (b.Top + b.Height / 2.0);

            double mesafeKare = farkX * farkX + farkY * farkY;
            double toplam = yaricapA + yaricapB;

            return mesafeKare < toplam * toplam;
        }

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
