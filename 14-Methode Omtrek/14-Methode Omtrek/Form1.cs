using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14_Methode_Omtrek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double BerekenOppervlakte(double lengte, double breedte)
        {
            return lengte + breedte + lengte + breedte;
        }

        private void btnBereken_Click(object sender, EventArgs e)
        {
            try
            {
                double lengte = Convert.ToDouble(txtLengte.Text.Trim());
                double breedte = Convert.ToDouble(txtBreedte.Text.Trim());

                double oppervlakte = BerekenOppervlakte(lengte, breedte);

                lblUitkomst.Text = oppervlakte.ToString();
            }
            catch
            {
                MessageBox.Show("alleen cijfers");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
