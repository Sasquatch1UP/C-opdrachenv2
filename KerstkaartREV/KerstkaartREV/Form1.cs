using System;
using System.Media;
using System.Windows.Forms;

namespace KerstkaartREV
{
    public partial class Form1 : Form
    {
        Timer animTimer;
        int fase = 0;

        SoundPlayer muziek;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 1565;
            this.Height = 993;
            this.DoubleBuffered = true;


            muziek = new SoundPlayer(Properties.Resources.Festive);
            muziek.PlayLooping();


            pbSanta.Visible = true;
            pbTree.Visible = true;
            pbPresent.Visible = false;
            pbSled.Visible = false;
            pbCard.Visible = false;
            lblCardText.Visible = false;


            animTimer = new Timer();
            animTimer.Interval = 30;
            animTimer.Tick += AnimTimer_Tick;
            animTimer.Start();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {

            if (fase == 0)
            {
                pbSanta.Left += 4;

                if (pbSanta.Left >= 900)
                {
                    fase = 1;
                }
            }


            else if (fase == 1)
            {
                pbPresent.Visible = true;
                fase = 2;
            }


            else if (fase == 2)
            {
                pbSanta.Visible = false;

                pbSled.Left = pbSanta.Left;
                pbSled.Top = pbSanta.Top;
                pbSled.Visible = true;

                fase = 3;
            }


            else if (fase == 3)
            {
                pbSled.Left -= 6;

                if (pbSled.Right < 0)
                {
                    fase = 4;
                }
            }


            else if (fase == 4)
            {
                if (!pbCard.Visible)
                {
                    pbCard.Visible = true;
                    pbCard.BringToFront();
                }

                pbCard.Width += 14;
                pbCard.Height += 9;
                pbCard.Left -= 7;
                pbCard.Top -= 5;


                lblCardText.Visible = true;
                lblCardText.BringToFront();

                lblCardText.Left = pbCard.Left + (pbCard.Width - lblCardText.Width) / 2;
                lblCardText.Top = pbCard.Top + (pbCard.Height - lblCardText.Height) / 2;

                if (pbCard.Width >= 700)
                {
                    fase = 5;
                }
            }


            else if (fase == 5)
            {
                animTimer.Stop();
            }
        }
    }
}
