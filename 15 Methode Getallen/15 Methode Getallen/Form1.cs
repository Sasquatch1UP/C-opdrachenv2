using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace _15_Methode_Getallen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                double getal1 = Convert.ToDouble(txtGetal1.Text);
                double getal2 = Convert.ToDouble(txtGetal2.Text);

                lblSom.Text = getal1 + " + " + getal2 + " = " + (getal1 + getal2);
            }
            catch
            {
                MessageBox.Show("aleen cijfers", "foutmelding");
            }


        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            txtGetal1.Clear();
            txtGetal2.Clear();
            lblSom.Text = "";
        }
    }
}
