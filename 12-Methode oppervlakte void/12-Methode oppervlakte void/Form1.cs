using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _12_Methode_oppervlakte_void
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BerekenOppervlakte()
        {
            try
            {
                double lengte = Convert.ToDouble(txtLengte.Text.Trim());
                double breedte = Convert.ToDouble(txtBreedte.Text.Trim());

                double oppervlakte = lengte * breedte;
                lblUitkomst.Text = oppervlakte.ToString();
            }
            catch
            {
                MessageBox.Show("Voer alleen cijfers in voor lengte en breedte!");
            }
        }

        private void btnBereken_Click(object sender, EventArgs e)
        {
            BerekenOppervlakte();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}