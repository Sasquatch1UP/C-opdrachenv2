namespace _11_Tafeltjes_maken_met_eigen_keuze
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTafels = new System.Windows.Forms.Label();
            this.txtTafels = new System.Windows.Forms.TextBox();
            this.lblAntwoord = new System.Windows.Forms.Label();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblVermedigvuldig = new System.Windows.Forms.Label();
            this.txtVermedigvuldig = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Location = new System.Drawing.Point(297, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 97);
            this.label1.TabIndex = 2;
            this.label1.Text = "while loop tafeltjes maken met eige keuzen";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTafels
            // 
            this.lblTafels.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblTafels.Location = new System.Drawing.Point(56, 205);
            this.lblTafels.Name = "lblTafels";
            this.lblTafels.Size = new System.Drawing.Size(123, 23);
            this.lblTafels.TabIndex = 6;
            this.lblTafels.Text = "Kies tafel";
            this.lblTafels.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTafels
            // 
            this.txtTafels.Location = new System.Drawing.Point(213, 207);
            this.txtTafels.Name = "txtTafels";
            this.txtTafels.Size = new System.Drawing.Size(60, 20);
            this.txtTafels.TabIndex = 7;
            // 
            // lblAntwoord
            // 
            this.lblAntwoord.Location = new System.Drawing.Point(297, 138);
            this.lblAntwoord.Name = "lblAntwoord";
            this.lblAntwoord.Size = new System.Drawing.Size(209, 386);
            this.lblAntwoord.TabIndex = 8;
            this.lblAntwoord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAntwoord.Click += new System.EventHandler(this.lblAntwoord_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(582, 274);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(121, 75);
            this.btnCheck.TabIndex = 9;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblVermedigvuldig
            // 
            this.lblVermedigvuldig.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblVermedigvuldig.Location = new System.Drawing.Point(12, 244);
            this.lblVermedigvuldig.Name = "lblVermedigvuldig";
            this.lblVermedigvuldig.Size = new System.Drawing.Size(167, 23);
            this.lblVermedigvuldig.TabIndex = 10;
            this.lblVermedigvuldig.Text = "tot welk getal vermedigvuldigen?";
            this.lblVermedigvuldig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtVermedigvuldig
            // 
            this.txtVermedigvuldig.Location = new System.Drawing.Point(213, 247);
            this.txtVermedigvuldig.Name = "txtVermedigvuldig";
            this.txtVermedigvuldig.Size = new System.Drawing.Size(60, 20);
            this.txtVermedigvuldig.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(801, 533);
            this.Controls.Add(this.txtVermedigvuldig);
            this.Controls.Add(this.lblVermedigvuldig);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.lblAntwoord);
            this.Controls.Add(this.txtTafels);
            this.Controls.Add(this.lblTafels);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTafels;
        private System.Windows.Forms.TextBox txtTafels;
        private System.Windows.Forms.Label lblAntwoord;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblVermedigvuldig;
        private System.Windows.Forms.TextBox txtVermedigvuldig;
    }
}

