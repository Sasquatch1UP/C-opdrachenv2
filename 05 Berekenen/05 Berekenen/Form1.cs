using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05_Berekenen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rekenbewerking_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btwUitvoeren_Click(object sender, EventArgs e)
        {

            double plus = double.Parse(txtPlus.Text);
            double is1 = double.Parse(txtIs1.Text);
            txtAntwoord1.Text = (plus + is1).ToString();

            double min = double.Parse(txtMin.Text);
            double is2 = double.Parse(txtIs2.Text);
            txtAntwoord2.Text = (min - is2).ToString(); 

            double keer = double.Parse(txtKeer.Text);
            double is3 = double.Parse(txtIs3.Text);
            txtAntwoord3.Text = (keer * is3).ToString();

            double gedeeld = double.Parse(txtGedeeld.Text);
            double is4 = double.Parse(txtIs4.Text);
            txtAntwoord4.Text = (gedeeld / is4).ToString();
        }

        private void btnVerlaat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
