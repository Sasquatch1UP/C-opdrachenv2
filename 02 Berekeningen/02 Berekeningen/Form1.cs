using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02_Berekeningen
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

        private void button1_Click(object sender, EventArgs e)
        {
            //waarden
            int a = 10;
            double b = 20.50;
            double c = 50.10;
            int d = 20;

            //som
            double ansA = a + b + c + d;
            label3.Text = ansA.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //waarden
            int a = 10;
            double b = 20.50;
            double c = 50.10;
            int d = 20;

            //som
            double ansD = a / b / c / d;
            label3.Text = ansD.ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //waarden
            int a = 10;
            double b = 20.50;
            double c = 50.10;
            int d = 20;

            //som
            double ansC = a * b * c * d;
            label3.Text = ansC.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //waarden
            int a = 10;
            double b = 20.50;
            double c = 50.10;
            int d = 20;

            //som
            double ansB = a - b - c - d;
            label3.Text = ansB.ToString();

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        
        {
           
        }
    }
}
