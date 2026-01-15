namespace _12_Methode_oppervlakte_void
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
            this.lblLengte.Location = new System.Drawing.Point(144, 110);
            this.lblLengte.Name = "lblLengte";
            this.lblLengte.Size = new System.Drawing.Size(100, 23);
            this.lblLengte.TabIndex = 0;
            this.lblLengte.Text = "Lengte";
            this.lblLengte.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBreedte
            // 
            this.lblBreedte.Location = new System.Drawing.Point(144, 147);
            this.lblBreedte.Name = "lblBreedte";
            this.lblBreedte.Size = new System.Drawing.Size(100, 23);
            this.lblBreedte.TabIndex = 1;
            this.lblBreedte.Text = "Breedte";
            this.lblBreedte.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBerekening
            // 
            this.lblBerekening.Location = new System.Drawing.Point(144, 209);
            this.lblBerekening.Name = "lblBerekening";
            this.lblBerekening.Size = new System.Drawing.Size(100, 23);
            this.lblBerekening.TabIndex = 2;
            this.lblBerekening.Text = "Uitkomst";
            this.lblBerekening.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLengte
            // 
            this.txtLengte.Location = new System.Drawing.Point(266, 112);
            this.txtLengte.Name = "txtLengte";
            this.txtLengte.Size = new System.Drawing.Size(100, 20);
            this.txtLengte.TabIndex = 3;
            // 
            // txtBreedte
            // 
            this.txtBreedte.Location = new System.Drawing.Point(266, 149);
            this.txtBreedte.Name = "txtBreedte";
            this.txtBreedte.Size = new System.Drawing.Size(100, 20);
            this.txtBreedte.TabIndex = 5;
            // 
            // lblUitkomst
            // 
            this.lblUitkomst.BackColor = System.Drawing.SystemColors.Info;
            this.lblUitkomst.Location = new System.Drawing.Point(263, 209);
            this.lblUitkomst.Name = "lblUitkomst";
            this.lblUitkomst.Size = new System.Drawing.Size(86, 23);
            this.lblUitkomst.TabIndex = 6;
            this.lblUitkomst.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBereken
            // 
            this.btnBereken.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnBereken.Location = new System.Drawing.Point(227, 304);
            this.btnBereken.Name = "btnBereken";
            this.btnBereken.Size = new System.Drawing.Size(122, 61);
            this.btnBereken.TabIndex = 7;
            this.btnBereken.Text = "Bereken Oppervlakte";
            this.btnBereken.UseVisualStyleBackColor = false;
            this.btnBereken.Click += new System.EventHandler(this.btnBereken_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnBack.Location = new System.Drawing.Point(416, 304);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(122, 61);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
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
            this.Text = "Form1";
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

