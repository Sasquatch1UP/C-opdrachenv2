using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _08_maanden_Switch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string maand = txtMaand.Text.Trim().ToLower();

            switch (maand)
            {
                case "januari":
                    lblUitvoer.Text = "Wintermaand";
                    break;
                case "februari":
                    lblUitvoer.Text = "Sprokkelmaand";
                    break;
                case "maart":
                    lblUitvoer.Text = "Lentemaand";
                    break;
                case "april":
                    lblUitvoer.Text = "Grasmaand";
                    break;
                case "mei":
                    lblUitvoer.Text = "Bloeimaand";
                    break;
                case "juni":
                    lblUitvoer.Text = "Zomermaand";
                    break;
                case "juli":
                    lblUitvoer.Text = "Hooimaand";
                    break;
                case "augustus":
                    lblUitvoer.Text = "Oogstmaand";
                    break;
                case "september":
                    lblUitvoer.Text = "Herfstmaand";
                    break;
                case "oktober":
                    lblUitvoer.Text = "Wijnmaand";
                    break;
                case "november":
                    lblUitvoer.Text = "Relaxmaand";
                    break;
                case "december":
                    lblUitvoer.Text = "Sneeuwmaand";
                    break;
                default:
                    lblUitvoer.Text = "Onbekende maand!";
                    break;
            }

        }
    }
}
