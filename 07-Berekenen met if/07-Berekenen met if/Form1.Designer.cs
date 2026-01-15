namespace _07_Berekenen_met_if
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
            this.lblRekenBewerking = new System.Windows.Forms.Label();
            this.txtBox1 = new System.Windows.Forms.TextBox();
            this.txtMultiNummers = new System.Windows.Forms.TextBox();
            this.txtBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnUitvoeren = new System.Windows.Forms.Button();
            this.lblAntwoorden = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblRekenBewerking
            // 
            this.lblRekenBewerking.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblRekenBewerking.Location = new System.Drawing.Point(297, 78);
            this.lblRekenBewerking.Name = "lblRekenBewerking";
            this.lblRekenBewerking.Size = new System.Drawing.Size(174, 85);
            this.lblRekenBewerking.TabIndex = 1;
            this.lblRekenBewerking.Text = "Rekenbewerking";
            this.lblRekenBewerking.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBox1
            // 
            this.txtBox1.Location = new System.Drawing.Point(129, 189);
            this.txtBox1.Name = "txtBox1";
            this.txtBox1.Size = new System.Drawing.Size(150, 20);
            this.txtBox1.TabIndex = 2;
            this.txtBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtMultiNummers
            // 
            this.txtMultiNummers.Location = new System.Drawing.Point(300, 189);
            this.txtMultiNummers.Name = "txtMultiNummers";
            this.txtMultiNummers.Size = new System.Drawing.Size(46, 20);
            this.txtMultiNummers.TabIndex = 3;
            // 
            // txtBox2
            // 
            this.txtBox2.Location = new System.Drawing.Point(369, 189);
            this.txtBox2.Name = "txtBox2";
            this.txtBox2.Size = new System.Drawing.Size(139, 20);
            this.txtBox2.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(540, 192);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "=";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnUitvoeren
            // 
            this.btnUitvoeren.Location = new System.Drawing.Point(300, 241);
            this.btnUitvoeren.Name = "btnUitvoeren";
            this.btnUitvoeren.Size = new System.Drawing.Size(110, 38);
            this.btnUitvoeren.TabIndex = 7;
            this.btnUitvoeren.Text = "Uitvoeren";
            this.btnUitvoeren.UseVisualStyleBackColor = true;
            this.btnUitvoeren.Click += new System.EventHandler(this.btnUitvoeren_Click);
            // 
            // lblAntwoorden
            // 
            this.lblAntwoorden.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblAntwoorden.Location = new System.Drawing.Point(603, 189);
            this.lblAntwoorden.Name = "lblAntwoorden";
            this.lblAntwoorden.Size = new System.Drawing.Size(98, 29);
            this.lblAntwoorden.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(748, 311);
            this.Controls.Add(this.lblAntwoorden);
            this.Controls.Add(this.btnUitvoeren);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBox2);
            this.Controls.Add(this.txtMultiNummers);
            this.Controls.Add(this.txtBox1);
            this.Controls.Add(this.lblRekenBewerking);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblRekenBewerking;
        private System.Windows.Forms.TextBox txtBox1;
        private System.Windows.Forms.TextBox txtMultiNummers;
        private System.Windows.Forms.TextBox txtBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnUitvoeren;
        private System.Windows.Forms.Label lblAntwoorden;
    }
}

