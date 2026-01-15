using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _07_Berekenen_met_if
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnUitvoeren_Click(object sender, EventArgs e)
        {

            double Box1 = Convert.ToDouble(txtBox1.Text);
            double Box2 = Convert.ToDouble(txtBox2.Text);

            string reken = txtMultiNummers.Text;

            if (reken == "+")
            {
                lblAntwoorden.Text = (Box1 + Box2).ToString();
            }
            else if (reken == "-")
            {
                lblAntwoorden.Text = (Box1 - Box2).ToString();
            }
            else if (reken == "*")
            {
                lblAntwoorden.Text = (Box1 * Box2).ToString();
            }
            else if (reken == "/")
            {
                lblAntwoorden.Text = (Box1 / Box2).ToString();
            }
        }
    }
    }
    
