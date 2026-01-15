using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10_met_while_de_tafeltjes_van_10_schrijven
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            int tafel = Convert.ToInt32(txtTafels.Text);
            int i = 1;
            string uitvoer = "";

            while (i <= 10)
            {
                uitvoer += i + " * " + tafel + " = " + (i * tafel) + "\n";
                i++;
            }

            lblAntwoord.Text = uitvoer;
        }
    }
}
