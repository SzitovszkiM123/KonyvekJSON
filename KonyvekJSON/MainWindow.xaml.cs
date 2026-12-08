using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KonyvekJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Konyvtar
        {
            public List<Konyv> konyvtar { get; set; }
        }

        public class Konyv
        {
            public string cim { get; set; }
            public List<string> szerzok { get; set; }
            public Kiado kiado { get; set; }
            public int oldalszam { get; set; }
            public List<string> kategoriak { get; set; }
            public int ar { get; set; }
            public bool elkeszult { get; set; }

            public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
            {
                this.cim = cim;
                this.szerzok = szerzok;
                this.kiado = kiado;
                this.oldalszam = oldalszam;
                this.kategoriak = kategoriak;
                this.ar = ar;
                this.elkeszult = elkeszult;
            }
            public class Kiado
            {
                public string nev { get; set; }
                public int kiadas_ev { get; set; }
                public string orszag { get; set; }

                public Kiado(string nev, int kiadas_ev, string orszag)
                {
                    this.nev = nev;
                    this.kiadas_ev = kiadas_ev;
                    this.orszag = orszag;
                }
            }
            public class KonyvSor
            {
                public string cim { get; set; }
                public string szerzok { get; set; }
                public string kiado { get; set; }
                public int kiadas_ev { get; set; }
                public string orszag { get; set; }
                public int oldalszam { get; set; }
                public string kategoriak { get; set; }
                public int ar { get; set; }
                public bool elkeszult { get; set; }

                public Konyv konyv;

                public KonyvSor(Konyv k)
                {
                    this.konyv = k;
                    this.cim = k.cim;
                    this.szerzok = listaSzoveg(k.szerzok);
                    this.kiado = k.kiado.nev;
                    this.kiadas_ev = k.kiado.kiadas_ev;
                    this.orszag = k.kiado.orszag;
                    this.oldalszam = k.oldalszam;
                    this.kategoriak = listaSzoveg(k.kategoriak);
                    this.ar = k.ar;
                    this.elkeszult = k.elkeszult;
                }
            }
        }
    }
}