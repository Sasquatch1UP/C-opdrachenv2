namespace _10_met_while_de_tafeltjes_van_10_schrijven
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
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Location = new System.Drawing.Point(293, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 97);
            this.label1.TabIndex = 1;
            this.label1.Text = "for loop tafeltjes van 10 (while)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTafels
            // 
            this.lblTafels.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblTafels.Location = new System.Drawing.Point(65, 198);
            this.lblTafels.Name = "lblTafels";
            this.lblTafels.Size = new System.Drawing.Size(123, 23);
            this.lblTafels.TabIndex = 5;
            this.lblTafels.Text = "Kies tafels van 1 - 10";
            this.lblTafels.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTafels
            // 
            this.txtTafels.Location = new System.Drawing.Point(221, 200);
            this.txtTafels.Name = "txtTafels";
            this.txtTafels.Size = new System.Drawing.Size(60, 20);
            this.txtTafels.TabIndex = 6;
            // 
            // lblAntwoord
            // 
            this.lblAntwoord.Location = new System.Drawing.Point(280, 252);
            this.lblAntwoord.Name = "lblAntwoord";
            this.lblAntwoord.Size = new System.Drawing.Size(209, 167);
            this.lblAntwoord.TabIndex = 7;
            this.lblAntwoord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(567, 345);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(100, 44);
            this.btnCheck.TabIndex = 8;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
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
    }
}

