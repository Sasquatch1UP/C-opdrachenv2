using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06_if_else
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSubmit_Click(object sender, EventArgs e)
        {
            string naam = txtNaam.Text;
            string achternaam = txtAchternaam.Text;
            double spaarBedrag = Convert.ToDouble(txtSpaarbedrach.Text);

            double rente;

            if (spaarBedrag <= 10000)
            {
                rente = spaarBedrag * 0.015;
            }
            else
            {
                rente = spaarBedrag * 0.02;
            }

            lblAntwoord.Text = naam + " " + achternaam + " ontvangt voor een spaarbedrag van " +
                               spaarBedrag + " aan rente: " + rente;
        }
private void btnBereken_Click(object sender, EventArgs e)
        {

        }

        private void lblBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
