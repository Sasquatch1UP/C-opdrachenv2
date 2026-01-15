using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11_Tafeltjes_maken_met_eigen_keuze
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblAntwoord_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            int tafel = Convert.ToInt32(txtTafels.Text);
            int max = Convert.ToInt32(txtVermedigvuldig.Text);
            int i = 1;
            string uitvoer = "";

            while (i <= max)
            {
                uitvoer += i + " * " + tafel + " = " + (i * tafel) + "\n";
                i++; 
            }

            lblAntwoord.Text = uitvoer;

        }

    }
}

