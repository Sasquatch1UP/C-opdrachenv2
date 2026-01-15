namespace _15_Methode_Getallen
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
            this.lblGetal1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblGetal2 = new System.Windows.Forms.Label();
            this.txtGetal1 = new System.Windows.Forms.TextBox();
            this.txtGetal2 = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnClean = new System.Windows.Forms.Button();
            this.lblSom = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(253, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Opdracht 15 - Methode Getallen";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGetal1
            // 
            this.lblGetal1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblGetal1.Location = new System.Drawing.Point(163, 132);
            this.lblGetal1.Name = "lblGetal1";
            this.lblGetal1.Size = new System.Drawing.Size(83, 39);
            this.lblGetal1.TabIndex = 3;
            this.lblGetal1.Text = "Getal1";
            this.lblGetal1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(163, 232);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 39);
            this.label2.TabIndex = 4;
            this.label2.Text = "Som";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGetal2
            // 
            this.lblGetal2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblGetal2.Location = new System.Drawing.Point(163, 180);
            this.lblGetal2.Name = "lblGetal2";
            this.lblGetal2.Size = new System.Drawing.Size(83, 39);
            this.lblGetal2.TabIndex = 5;
            this.lblGetal2.Text = "Getal2";
            this.lblGetal2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtGetal1
            // 
            this.txtGetal1.Location = new System.Drawing.Point(296, 138);
            this.txtGetal1.Name = "txtGetal1";
            this.txtGetal1.Size = new System.Drawing.Size(164, 26);
            this.txtGetal1.TabIndex = 6;
            // 
            // txtGetal2
            // 
            this.txtGetal2.Location = new System.Drawing.Point(296, 193);
            this.txtGetal2.Name = "txtGetal2";
            this.txtGetal2.Size = new System.Drawing.Size(164, 26);
            this.txtGetal2.TabIndex = 8;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnStart.Location = new System.Drawing.Point(235, 316);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(101, 37);
            this.btnStart.TabIndex = 9;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnClean
            // 
            this.btnClean.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnClean.Location = new System.Drawing.Point(371, 316);
            this.btnClean.Name = "btnClean";
            this.btnClean.Size = new System.Drawing.Size(101, 37);
            this.btnClean.TabIndex = 10;
            this.btnClean.Text = "Clean";
            this.btnClean.UseVisualStyleBackColor = false;
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
            // 
            // lblSom
            // 
            this.lblSom.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblSom.Location = new System.Drawing.Point(296, 241);
            this.lblSom.Name = "lblSom";
            this.lblSom.Size = new System.Drawing.Size(164, 30);
            this.lblSom.TabIndex = 11;
            this.lblSom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblSom);
            this.Controls.Add(this.btnClean);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtGetal2);
            this.Controls.Add(this.txtGetal1);
            this.Controls.Add(this.lblGetal2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblGetal1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGetal1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblGetal2;
        private System.Windows.Forms.TextBox txtGetal1;
        private System.Windows.Forms.TextBox txtGetal2;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.Label lblSom;
    }
}

