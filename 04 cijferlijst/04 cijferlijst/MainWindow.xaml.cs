using System;
using System.Collections.Generic;
using System.Linq;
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

namespace _04_cijferlijst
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

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            string Voornaam = txtVoorNaam.Text;
            string Achternaam = txtAchterNaam.Text;
            int engels = int.Parse(txtEngels.Text);
            int nederlands = int.Parse(txtNederlands.Text);
            int AO = int.Parse(txtAO.Text);
            int IA = int.Parse(txtIA.Text);

            double gemiddelde = (engels + nederlands + AO + IA) / 4.0;

            txtTextVak.Content =
                Voornaam + " " + Achternaam + "\n" +
                "Engels: " + engels + "\n" +
                "Nederlands: " + nederlands + "\n" +
                "AO: " + AO + "\n" +
                "IA: " + IA + "\n" +
                "Gemiddelde: " + gemiddelde;



        }
    }
}
