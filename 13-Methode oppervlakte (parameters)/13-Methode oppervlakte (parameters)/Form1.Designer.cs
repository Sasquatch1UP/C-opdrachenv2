namespace _13_Methode_oppervlakte__parameters_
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
            this.lblLengte = new System.Windows.Forms.Label();
            this.lblBreedte = new System.Windows.Forms.Label();
            this.lblBerekening = new System.Windows.Forms.Label();
            this.txtLengte = new System.Windows.Forms.TextBox();
            this.txtBreedte = new System.Windows.Forms.TextBox();
            this.lblUitkomst = new System.Windows.Forms.Label();
            this.btnBereken = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblLengte
            // 
            this.lblLengte.Location = new System.Drawing.Point(87, 24);
            this.lblLengte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLengte.Name = "lblLengte";
            this.lblLengte.Size = new System.Drawing.Size(150, 35);
            this.lblLengte.TabIndex = 1;
            this.lblLengte.Text = "Lengte";
            this.lblLengte.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBreedte
            // 
            this.lblBreedte.Location = new System.Drawing.Point(87, 89);
            this.lblBreedte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBreedte.Name = "lblBreedte";
            this.lblBreedte.Size = new System.Drawing.Size(150, 35);
            this.lblBreedte.TabIndex = 2;
            this.lblBreedte.Text = "Breedte";
            this.lblBreedte.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBerekening
            // 
            this.lblBerekening.Location = new System.Drawing.Point(87, 193);
            this.lblBerekening.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBerekening.Name = "lblBerekening";
            this.lblBerekening.Size = new System.Drawing.Size(150, 35);
            this.lblBerekening.TabIndex = 3;
            this.lblBerekening.Text = "Uitkomst";
            this.lblBerekening.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLengte
            // 
            this.txtLengte.Location = new System.Drawing.Point(268, 28);
            this.txtLengte.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLengte.Name = "txtLengte";
            this.txtLengte.Size = new System.Drawing.Size(148, 26);
            this.txtLengte.TabIndex = 4;
            // 
            // txtBreedte
            // 
            this.txtBreedte.Location = new System.Drawing.Point(268, 93);
            this.txtBreedte.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBreedte.Name = "txtBreedte";
            this.txtBreedte.Size = new System.Drawing.Size(148, 26);
            this.txtBreedte.TabIndex = 6;
            // 
            // lblUitkomst
            // 
            this.lblUitkomst.BackColor = System.Drawing.SystemColors.Info;
            this.lblUitkomst.Location = new System.Drawing.Point(264, 193);
            this.lblUitkomst.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUitkomst.Name = "lblUitkomst";
            this.lblUitkomst.Size = new System.Drawing.Size(129, 35);
            this.lblUitkomst.TabIndex = 7;
            this.lblUitkomst.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBereken
            // 
            this.btnBereken.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnBereken.Location = new System.Drawing.Point(179, 297);
            this.btnBereken.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBereken.Name = "btnBereken";
            this.btnBereken.Size = new System.Drawing.Size(183, 94);
            this.btnBereken.TabIndex = 8;
            this.btnBereken.Text = "Bereken Oppervlakte";
            this.btnBereken.UseVisualStyleBackColor = false;
            this.btnBereken.Click += new System.EventHandler(this.btnBereken_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnBack.Location = new System.Drawing.Point(482, 297);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(183, 94);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnBereken);
            this.Controls.Add(this.lblUitkomst);
            this.Controls.Add(this.txtBreedte);
            this.Controls.Add(this.txtLengte);
            this.Controls.Add(this.lblBerekening);
            this.Controls.Add(this.lblBreedte);
            this.Controls.Add(this.lblLengte);
            this.Name = "Form1";
            this.Text = "V";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLengte;
        private System.Windows.Forms.Label lblBreedte;
        private System.Windows.Forms.Label lblBerekening;
        private System.Windows.Forms.TextBox txtLengte;
        private System.Windows.Forms.TextBox txtBreedte;
        private System.Windows.Forms.Label lblUitkomst;
        private System.Windows.Forms.Button btnBereken;
        private System.Windows.Forms.Button btnBack;
    }
}

