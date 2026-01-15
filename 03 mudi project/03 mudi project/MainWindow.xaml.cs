using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _03_mudi_project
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

        private void txtVoornaam_TextChanged(object sender, TextChangedEventArgs e)
        {
        

        }

        private void TxtArtiekel_TextChanged(object sender, TextChangedEventArgs e)
        {

        }



        private void Factuur_Click(object sender, RoutedEventArgs e)
        {
            string voorNaam = txtVoornaam.Text;
            string achterNaam = txtAchternaam.Text;

            string artiekel1 = txtArtiekel.Text;
            string artiekel2 = txtArtiekelk2.Text;

            int aantal1 = Convert.ToInt32(txtAantal1.Text);
            int aantal2 = Convert.ToInt32(txtAantal2.Text);

            double prijs1 = 13.59;
            double prijs2 = 35.11;

            double bedrag1 = prijs1 * aantal1;
            double bedrag2 = prijs2 * aantal2;

            double subtotaal = bedrag1 + bedrag2;

            lblVulVak.Content =
                voorNaam + " " + achterNaam + "\n" +
                artiekel1 + " " + aantal1 + " Kost " + bedrag1 + "\n" +
                artiekel2 + " " + aantal2 + " Kost " + bedrag2 + "\n" +
                "Subtotaal = " + subtotaal;

        }
    }
}
