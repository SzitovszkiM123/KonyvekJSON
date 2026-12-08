using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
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

        public MainWindow()
        {
            InitializeComponent();
        }

        Konyvtar adatok;

        public static string listaSzoveg(List<string> lista)
        {
            string szoveg = "";

            foreach (string elem in lista)
            {
                if (szoveg != "")
                {
                    szoveg = szoveg + ", ";
                }
                szoveg = szoveg + elem;
            }

            return szoveg;
        }

        private List<string> listaFeldolgozas(string szoveg)
        {
            List<string> lista = new List<string>();

            foreach (string resz in szoveg.Split(','))
            {
                string tiszta = resz.Trim();

                if (tiszta != "")
                {
                    lista.Add(tiszta);
                }
            }

            return lista;
        }

        private void frissites()
        {
            List<KonyvSor> sorok = new List<KonyvSor>();

            foreach (Konyv k in adatok.konyvtar)
            {
                sorok.Add(new KonyvSor(k));
            }

            dataGrid.ItemsSource = sorok;
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            try
            {
                string jsonfile = File.ReadAllText("konyvek.json");

                adatok = JsonSerializer.Deserialize<Konyvtar>(jsonfile);

                frissites();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                if (adatok == null)
                {
                    adatok = new Konyvtar();
                    adatok.konyvtar = new List<Konyv>();
                }

                Kiado ujkiado = new Kiado(
                    kiadonev.Text,
                    int.Parse(kiadasev.Text),
                    kiadoorszag.Text
                );

                Konyv ujkonyv = new Konyv(
                    cim.Text,
                    listaFeldolgozas(szerzok.Text),
                    ujkiado,
                    int.Parse(oldalszam.Text),
                    listaFeldolgozas(kategoriak.Text),
                    int.Parse(ar.Text),
                    elkeszult.Text == "Igen"
                );

                adatok.konyvtar.Add(ujkonyv);

                frissites();

                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<Konyvtar>(adatok, options);

            File.WriteAllText("konyvek.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is KonyvSor)
            {
                KonyvSor sor = (KonyvSor)dataGrid.SelectedItem;

                adatok.konyvtar.Remove(sor.konyv);

                frissites();

                jsonkiiras();
            }
        }

        private void modosit(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is KonyvSor)
                {
                    KonyvSor sor = (KonyvSor)dataGrid.SelectedItem;
                    Konyv k = sor.konyv;

                    k.cim = cim.Text;
                    k.szerzok = listaFeldolgozas(szerzok.Text);
                    k.kiado.nev = kiadonev.Text;
                    k.kiado.kiadas_ev = int.Parse(kiadasev.Text);
                    k.kiado.orszag = kiadoorszag.Text;
                    k.oldalszam = int.Parse(oldalszam.Text);
                    k.kategoriak = listaFeldolgozas(kategoriak.Text);
                    k.ar = int.Parse(ar.Text);
                    k.elkeszult = elkeszult.Text == "Igen";

                    frissites();

                    jsonkiiras();

                    MessageBox.Show("Sikeres módosítás!");
                }
                else
                {
                    MessageBox.Show("Válassz ki egy könyvet!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void betoletes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is KonyvSor)
            {
                KonyvSor sor = (KonyvSor)dataGrid.SelectedItem;
                Konyv k = sor.konyv;

                cim.Text = k.cim;
                szerzok.Text = listaSzoveg(k.szerzok);
                kiadonev.Text = k.kiado.nev;
                kiadasev.Text = "" + k.kiado.kiadas_ev;
                kiadoorszag.Text = k.kiado.orszag;
                oldalszam.Text = "" + k.oldalszam;
                kategoriak.Text = listaSzoveg(k.kategoriak);
                ar.Text = "" + k.ar;

                if (k.elkeszult)
                {
                    elkeszult.Text = "Igen";
                }
                else
                {
                    elkeszult.Text = "Nem";
                }
            }
        }
    }
}