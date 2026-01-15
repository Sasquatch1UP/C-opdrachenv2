namespace KerstkaartREV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pbSled = new System.Windows.Forms.PictureBox();
            this.pbPresent = new System.Windows.Forms.PictureBox();
            this.pbTree = new System.Windows.Forms.PictureBox();
            this.pbCard = new System.Windows.Forms.PictureBox();
            this.pbSanta = new System.Windows.Forms.PictureBox();
            this.lblCardText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbSled)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPresent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSanta)).BeginInit();
            this.SuspendLayout();
            // 
            // pbSled
            // 
            this.pbSled.Image = ((System.Drawing.Image)(resources.GetObject("pbSled.Image")));
            this.pbSled.Location = new System.Drawing.Point(-399, 420);
            this.pbSled.Name = "pbSled";
            this.pbSled.Size = new System.Drawing.Size(222, 130);
            this.pbSled.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSled.TabIndex = 0;
            this.pbSled.TabStop = false;
            this.pbSled.Visible = false;
            // 
            // pbPresent
            // 
            this.pbPresent.Image = ((System.Drawing.Image)(resources.GetObject("pbPresent.Image")));
            this.pbPresent.Location = new System.Drawing.Point(1100, 620);
            this.pbPresent.Name = "pbPresent";
            this.pbPresent.Size = new System.Drawing.Size(116, 107);
            this.pbPresent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPresent.TabIndex = 1;
            this.pbPresent.TabStop = false;
            this.pbPresent.Visible = false;
            // 
            // pbTree
            // 
            this.pbTree.Image = ((System.Drawing.Image)(resources.GetObject("pbTree.Image")));
            this.pbTree.Location = new System.Drawing.Point(1050, 350);
            this.pbTree.Name = "pbTree";
            this.pbTree.Size = new System.Drawing.Size(279, 428);
            this.pbTree.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTree.TabIndex = 2;
            this.pbTree.TabStop = false;
            // 
            // pbCard
            // 
            this.pbCard.Image = ((System.Drawing.Image)(resources.GetObject("pbCard.Image")));
            this.pbCard.Location = new System.Drawing.Point(1100, 620);
            this.pbCard.Name = "pbCard";
            this.pbCard.Size = new System.Drawing.Size(10, 10);
            this.pbCard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCard.TabIndex = 3;
            this.pbCard.TabStop = false;
            this.pbCard.Visible = false;
            // 
            // pbSanta
            // 
            this.pbSanta.Image = ((System.Drawing.Image)(resources.GetObject("pbSanta.Image")));
            this.pbSanta.Location = new System.Drawing.Point(-300, 420);
            this.pbSanta.Name = "pbSanta";
            this.pbSanta.Size = new System.Drawing.Size(156, 215);
            this.pbSanta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSanta.TabIndex = 4;
            this.pbSanta.TabStop = false;
            // 
            // lblCardText
            // 
            this.lblCardText.BackColor = System.Drawing.Color.Transparent;
            this.lblCardText.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold);
            this.lblCardText.Location = new System.Drawing.Point(504, 508);
            this.lblCardText.Name = "lblCardText";
            this.lblCardText.Size = new System.Drawing.Size(438, 234);
            this.lblCardText.TabIndex = 5;
            this.lblCardText.Text = "Fijne kerst, Mudi!";
            this.lblCardText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1543, 937);
            this.Controls.Add(this.lblCardText);
            this.Controls.Add(this.pbSanta);
            this.Controls.Add(this.pbCard);
            this.Controls.Add(this.pbTree);
            this.Controls.Add(this.pbPresent);
            this.Controls.Add(this.pbSled);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbSled)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPresent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSanta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbSled;
        private System.Windows.Forms.PictureBox pbPresent;
        private System.Windows.Forms.PictureBox pbTree;
        private System.Windows.Forms.PictureBox pbCard;
        private System.Windows.Forms.PictureBox pbSanta;
        private System.Windows.Forms.Label lblCardText;
    }
}

