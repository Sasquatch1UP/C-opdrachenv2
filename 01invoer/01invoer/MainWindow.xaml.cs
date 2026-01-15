using System.Windows;
using System.Windows.Controls;

namespace _01invoer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = "Quinten";
            string lastName = "de Gier";

            label1.Content = name + " " + lastName;
        }
    }
}
