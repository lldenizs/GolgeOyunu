using System;
using System.Windows.Forms;

namespace GolgeOyunu
{
    internal static class Program
    {
        // Programın başlangıç noktası: ilk olarak GirisForm açılır
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GirisForm());
        }
    }
}
