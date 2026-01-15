using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_met_for_de_tafeltjes_van_10_schrijven
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {


            }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {

            int tafel = Convert.ToInt32(txtTafels.Text); 
            string uitvoer = ""; 

            for (int i = 1; i <= 10; i++) 
            {
                uitvoer += i + " * " + tafel + " = " + (i * tafel) + "\n"; 
            }

            lblAntwoord.Text = uitvoer; 
        }


    }
}

