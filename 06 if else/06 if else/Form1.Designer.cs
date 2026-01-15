namespace _06_if_else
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
            this.lblNaam = new System.Windows.Forms.Label();
            this.lblSpaarbedrach = new System.Windows.Forms.Label();
            this.lblAchternaam = new System.Windows.Forms.Label();
            this.lblAntwoord = new System.Windows.Forms.Label();
            this.txtNaam = new System.Windows.Forms.TextBox();
            this.txtAchternaam = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.txtSpaarbedrach = new System.Windows.Forms.TextBox();
            this.lblSubmit = new System.Windows.Forms.Button();
            this.lblBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNaam
            // 
            this.lblNaam.Location = new System.Drawing.Point(148, 108);
            this.lblNaam.Name = "lblNaam";
            this.lblNaam.Size = new System.Drawing.Size(65, 23);
            this.lblNaam.TabIndex = 0;
            this.lblNaam.Text = "Naam";
            // 
            // lblSpaarbedrach
            // 
            this.lblSpaarbedrach.Location = new System.Drawing.Point(62, 254);
            this.lblSpaarbedrach.Name = "lblSpaarbedrach";
            this.lblSpaarbedrach.Size = new System.Drawing.Size(151, 21);
            this.lblSpaarbedrach.TabIndex = 1;
            this.lblSpaarbedrach.Text = "Het spaarbedrach";
            // 
            // lblAchternaam
            // 
            this.lblAchternaam.Location = new System.Drawing.Point(99, 181);
            this.lblAchternaam.Name = "lblAchternaam";
            this.lblAchternaam.Size = new System.Drawing.Size(114, 21);
            this.lblAchternaam.TabIndex = 2;
            this.lblAchternaam.Text = "Achternaam";
            // 
            // lblAntwoord
            // 
            this.lblAntwoord.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lblAntwoord.Location = new System.Drawing.Point(278, 345);
            this.lblAntwoord.Name = "lblAntwoord";
            this.lblAntwoord.Size = new System.Drawing.Size(322, 146);
            this.lblAntwoord.TabIndex = 3;
            // 
            // txtNaam
            // 
            this.txtNaam.Location = new System.Drawing.Point(252, 105);
            this.txtNaam.Name = "txtNaam";
            this.txtNaam.Size = new System.Drawing.Size(119, 26);
            this.txtNaam.TabIndex = 4;
            // 
            // txtAchternaam
            // 
            this.txtAchternaam.Location = new System.Drawing.Point(252, 176);
            this.txtAchternaam.Name = "txtAchternaam";
            this.txtAchternaam.Size = new System.Drawing.Size(119, 26);
            this.txtAchternaam.TabIndex = 5;
            this.txtAchternaam.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox3.Location = new System.Drawing.Point(0, 0);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(926, 26);
            this.textBox3.TabIndex = 6;
            // 
            // txtSpaarbedrach
            // 
            this.txtSpaarbedrach.Location = new System.Drawing.Point(252, 249);
            this.txtSpaarbedrach.Name = "txtSpaarbedrach";
            this.txtSpaarbedrach.Size = new System.Drawing.Size(119, 26);
            this.txtSpaarbedrach.TabIndex = 7;
            // 
            // lblSubmit
            // 
            this.lblSubmit.Location = new System.Drawing.Point(282, 538);
            this.lblSubmit.Name = "lblSubmit";
            this.lblSubmit.Size = new System.Drawing.Size(125, 58);
            this.lblSubmit.TabIndex = 8;
            this.lblSubmit.Text = "Submit";
            this.lblSubmit.UseVisualStyleBackColor = true;
            this.lblSubmit.Click += new System.EventHandler(this.lblSubmit_Click);
            // 
            // lblBack
            // 
            this.lblBack.Location = new System.Drawing.Point(478, 538);
            this.lblBack.Name = "lblBack";
            this.lblBack.Size = new System.Drawing.Size(122, 58);
            this.lblBack.TabIndex = 9;
            this.lblBack.Text = "Back";
            this.lblBack.UseVisualStyleBackColor = true;
            this.lblBack.Click += new System.EventHandler(this.lblBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(926, 682);
            this.Controls.Add(this.lblBack);
            this.Controls.Add(this.lblSubmit);
            this.Controls.Add(this.txtSpaarbedrach);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.txtAchternaam);
            this.Controls.Add(this.txtNaam);
            this.Controls.Add(this.lblAntwoord);
            this.Controls.Add(this.lblAchternaam);
            this.Controls.Add(this.lblSpaarbedrach);
            this.Controls.Add(this.lblNaam);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaam;
        private System.Windows.Forms.Label lblSpaarbedrach;
        private System.Windows.Forms.Label lblAchternaam;
        private System.Windows.Forms.Label lblAntwoord;
        private System.Windows.Forms.TextBox txtNaam;
        private System.Windows.Forms.TextBox txtAchternaam;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox txtSpaarbedrach;
        private System.Windows.Forms.Button lblSubmit;
        private System.Windows.Forms.Button lblBack;
    }
}

