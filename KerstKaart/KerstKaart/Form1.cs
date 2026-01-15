using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace KerstKaart
{
    public partial class Form1 : Form
    {
        private Timer animationTimer;
        private int animStep = 0;
        private SoundPlayer music;

        // PictureBox Bitmaps
        private Bitmap treeBitmap;
        private Bitmap santaBitmap;
        private Bitmap presentBitmap;
        private Bitmap sledBitmap;
        private Bitmap cardBitmap;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Laad alle afbeeldingen als Bitmap (zorg dat deze bestanden bestaan)
            treeBitmap = new Bitmap("tree.png");
            santaBitmap = new Bitmap("santa.png");
            presentBitmap = new Bitmap("present.png");
            sledBitmap = new Bitmap("sled.png");
            cardBitmap = new Bitmap("card.png");

            // Zet de afbeeldingen in de PictureBoxes
            pbTree.Image = treeBitmap;
            pbSanta.Image = santaBitmap;
            pbPresent.Image = presentBitmap;
            pbSled.Image = sledBitmap;
            pbCard.Image = cardBitmap;

            // SizeMode zodat ze goed zichtbaar zijn
            pbTree.SizeMode = PictureBoxSizeMode.StretchImage;
            pbSanta.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPresent.SizeMode = PictureBoxSizeMode.StretchImage;
            pbSled.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCard.SizeMode = PictureBoxSizeMode.StretchImage;

            // Startposities
            pbTree.Left = 1300; pbTree.Top = 600; pbTree.Visible = true;

            pbSanta.Left = 50; pbSanta.Top = 800; pbSanta.Visible = true;

            pbPresent.Left = pbTree.Left + 50; pbPresent.Top = pbTree.Top + 200; pbPresent.Visible = false;

            pbSled.Left = 50; pbSled.Top = 750; pbSled.Visible = false;

            pbCard.Left = pbPresent.Left + 10; pbCard.Top = pbPresent.Top - 50; pbCard.Width = 50; pbCard.Height = 50; pbCard.Visible = false;

            nameLabel.Visible = false;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            string userName = nameInput.Text.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Vul je naam in!");
                return;
            }

            nameLabel.Text = userName;
            nameInput.Visible = false;
            startButton.Visible = false;

            // Speel muziek
            string musicFile = AppDomain.CurrentDomain.BaseDirectory + "Festive.wav";
            if (System.IO.File.Exists(musicFile))
            {
                music = new SoundPlayer(musicFile);
                music.PlayLooping();
            }

            // Start animatie timer
            animStep = 0;
            animationTimer = new Timer();
            animationTimer.Interval = 30;
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            int speed = 5;

            switch (animStep)
            {
                case 0: // Kerstman loopt naar boom
                    pbSanta.Left += speed;
                    if (pbSanta.Left >= pbTree.Left - 150)
                        animStep = 1;
                    break;

                case 1: // Kerstman laat cadeau achter
                    pbPresent.Visible = true;
                    animStep = 2;
                    break;

                case 2: // Kerstman verdwijnt, slee rijdt weg
                    pbSanta.Visible = false;
                    pbSled.Visible = true;
                    pbSled.Left += speed;
                    if (pbSled.Left > this.ClientSize.Width - pbSled.Width)
                        animStep = 3;
                    break;

                case 3: // Kaart groeit vanuit cadeau
                    pbCard.Visible = true;
                    if (pbCard.Width < 300)
                    {
                        pbCard.Width += 5;
                        pbCard.Height += 5;
                        pbCard.Left -= 2; // center groei
                        pbCard.Top -= 2;
                    }
                    else
                    {
                        nameLabel.Visible = true;
                        animationTimer.Stop();
                    }
                    break;
            }
        }

        // Event handlers om crashes te voorkomen
        private void scenePicture_Click(object sender, EventArgs e) { }
        private void nameInput_TextChanged(object sender, EventArgs e) { }
        private void nameLabel_Click(object sender, EventArgs e) { }
    }
}
