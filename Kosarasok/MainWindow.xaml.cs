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

namespace Kosarasok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public class Jatekos {
        
            public string JatekosNeve { get; set;}

            public string Csapat { get; set; }

            public int LejatszottMeccsek { get; set; }

            public int PontAtlag { get; set; }

            public int LepattanoAtlag { get; set; }

            public int HatekonysagiMutato { get; set; }


            public Jatekos(string jatekosNev, string csapat, int lejatszott, int pAtlag, int lAtlag, int hatekonysag) {
                this.JatekosNeve = jatekosNev;
                this.Csapat = csapat;
                this.LejatszottMeccsek = lejatszott;
                this.PontAtlag = pAtlag;
                this.LepattanoAtlag = lAtlag;
                this.HatekonysagiMutato = hatekonysag;
            }
        };



        public List<Jatekos> jatekosok = new List<Jatekos> {
            new Jatekos("Zsótér Máté", "Falco KC Szombathely", 22, 15, 5, 20),
new Jatekos("György Ákos", "Falco KC Szombathely", 20, 12, 4, 16),
new Jatekos("Bognár Tamás", "Alba Fehérvár", 21, 18, 6, 24),
new Jatekos("Váradi Dávid", "Alba Fehérvár", 19, 14, 7, 21),
new Jatekos("Hortobágyi Márk", "PVSK-Pannonpower", 22, 16, 5, 21),
new Jatekos("Pásztor Dávid", "PVSK-Pannonpower", 18, 10, 3, 13),
new Jatekos("Szabó Péter", "Sopron KC", 20, 20, 8, 28),
new Jatekos("Kiss Ádám", "Sopron KC", 21, 17, 6, 23),
new Jatekos("Nagy Levente", "DEAC", 19, 13, 5, 18),
new Jatekos("Tóth Bence", "DEAC", 22, 19, 7, 26),
new Jatekos("Farkas Máté", "ZTE KK", 20, 21, 9, 30),
new Jatekos("Kovács Balázs", "ZTE KK", 21, 16, 6, 22),
new Jatekos("Szalai Kristóf", "Falco KC Szombathely", 18, 14, 4, 18),
new Jatekos("Vincze Dániel", "Alba Fehérvár", 22, 22, 8, 30),
new Jatekos("Molnár Dávid", "Sopron KC", 17, 11, 5, 16)

            };




        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = jatekosok;
            dataGrid.Items.Refresh();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_10(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {

        }
    }
}