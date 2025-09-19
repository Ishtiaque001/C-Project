namespace Final_Project
{
    partial class Welcome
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.Cbutton = new System.Windows.Forms.Button();
            this.Adminbutton3 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.lol;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.Cbutton);
            this.panel1.Controls.Add(this.Adminbutton3);
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(-13, -9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1631, 780);
            this.panel1.TabIndex = 12;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkOrange;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(179, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1275, 66);
            this.label1.TabIndex = 10;
            this.label1.Text = "Welcome to our Repair and Fuel Filling Center\r\n\r\n\r\n\r\n\r\n\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Cbutton
            // 
            this.Cbutton.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Cbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbutton.Location = new System.Drawing.Point(358, 579);
            this.Cbutton.Name = "Cbutton";
            this.Cbutton.Size = new System.Drawing.Size(144, 66);
            this.Cbutton.TabIndex = 6;
            this.Cbutton.Text = "Log in as Customer";
            this.Cbutton.UseVisualStyleBackColor = false;
            this.Cbutton.Click += new System.EventHandler(this.Cbutton_Click);
            // 
            // Adminbutton3
            // 
            this.Adminbutton3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Adminbutton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adminbutton3.ForeColor = System.Drawing.Color.Black;
            this.Adminbutton3.Location = new System.Drawing.Point(1194, 579);
            this.Adminbutton3.Name = "Adminbutton3";
            this.Adminbutton3.Size = new System.Drawing.Size(131, 81);
            this.Adminbutton3.TabIndex = 8;
            this.Adminbutton3.Text = "Log in as Admin";
            this.Adminbutton3.UseVisualStyleBackColor = false;
            this.Adminbutton3.Click += new System.EventHandler(this.Adminbutton3_Click);
            // 
            // Welcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SpringGreen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1615, 753);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Name = "Welcome";
            this.Text = "Welcone";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Adminbutton3;
        private System.Windows.Forms.Button Cbutton;
        private System.Windows.Forms.Panel panel1;
    }
}

