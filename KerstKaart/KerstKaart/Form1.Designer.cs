namespace KerstKaart
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameInput = new System.Windows.Forms.TextBox();
            this.startButton = new System.Windows.Forms.Button();
            this.pbSled = new System.Windows.Forms.PictureBox();
            this.pbPresent = new System.Windows.Forms.PictureBox();
            this.pbSanta = new System.Windows.Forms.PictureBox();
            this.pbTree = new System.Windows.Forms.PictureBox();
            this.pbCard = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbSled)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPresent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSanta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCard)).BeginInit();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            this.nameLabel.BackColor = System.Drawing.Color.Transparent;
            this.nameLabel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.nameLabel.Location = new System.Drawing.Point(500, 500);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(146, 56);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.nameLabel.Visible = false;
            // 
            // nameInput
            // 
            this.nameInput.Location = new System.Drawing.Point(500, 900);
            this.nameInput.Name = "nameInput";
            this.nameInput.Size = new System.Drawing.Size(157, 26);
            this.nameInput.TabIndex = 1;
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(1350, 900);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(94, 56);
            this.startButton.TabIndex = 2;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // pbSled
            // 
            // pbSanta
            // 
            this.pbSanta.Location = new System.Drawing.Point(50, 800);
            this.pbSanta.Name = "pbSanta";
            this.pbSanta.Size = new System.Drawing.Size(100, 200);
            this.pbSanta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSanta.TabIndex = 5;
            this.pbSanta.TabStop = false;
            // 
            // pbTree
            // 
            this.pbTree.Location = new System.Drawing.Point(1300, 600);
            this.pbTree.Name = "pbTree";
            this.pbTree.Size = new System.Drawing.Size(200, 400);
            this.pbTree.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTree.TabIndex = 6;
            this.pbTree.TabStop = false;
            // 
            // pbCard
            // 
            this.pbCard.Location = new System.Drawing.Point(0, 0);
            this.pbCard.Name = "pbCard";
            this.pbCard.Size = new System.Drawing.Size(50, 50);
            this.pbCard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCard.TabIndex = 7;
            this.pbCard.TabStop = false;
            this.pbCard.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.pbCard);
            this.Controls.Add(this.pbTree);
            this.Controls.Add(this.pbSanta);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.nameInput);
            this.Controls.Add(this.nameLabel);
            this.Name = "Form1";
            this.Text = "Kerstkaart";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbSanta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameInput;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.PictureBox pbSanta;
        private System.Windows.Forms.PictureBox pbTree;
        private System.Windows.Forms.PictureBox pbCard;
    }
}
