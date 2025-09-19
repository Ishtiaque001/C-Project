namespace Final_Project
{
    partial class Clogin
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
            this.label3 = new System.Windows.Forms.Label();
            this.CutextBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Clooginbutton1 = new System.Windows.Forms.Button();
            this.Csignupbutton2 = new System.Windows.Forms.Button();
            this.CpasstextBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.CutextBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.Clooginbutton1);
            this.panel1.Controls.Add(this.Csignupbutton2);
            this.panel1.Controls.Add(this.CpasstextBox2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(484, 93);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(670, 566);
            this.panel1.TabIndex = 7;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(174, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(358, 37);
            this.label3.TabIndex = 6;
            this.label3.Text = "Customer Log in Form";
            // 
            // CutextBox1
            // 
            this.CutextBox1.BackColor = System.Drawing.Color.White;
            this.CutextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CutextBox1.Location = new System.Drawing.Point(341, 153);
            this.CutextBox1.Name = "CutextBox1";
            this.CutextBox1.Size = new System.Drawing.Size(272, 30);
            this.CutextBox1.TabIndex = 2;
            this.CutextBox1.TextChanged += new System.EventHandler(this.CutextBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(116, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Username";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Clooginbutton1
            // 
            this.Clooginbutton1.BackColor = System.Drawing.Color.Transparent;
            this.Clooginbutton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clooginbutton1.Location = new System.Drawing.Point(193, 444);
            this.Clooginbutton1.Name = "Clooginbutton1";
            this.Clooginbutton1.Size = new System.Drawing.Size(94, 63);
            this.Clooginbutton1.TabIndex = 4;
            this.Clooginbutton1.Text = "Log in";
            this.Clooginbutton1.UseVisualStyleBackColor = false;
            this.Clooginbutton1.Click += new System.EventHandler(this.Clooginbutton1_Click);
            // 
            // Csignupbutton2
            // 
            this.Csignupbutton2.BackColor = System.Drawing.Color.Transparent;
            this.Csignupbutton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Csignupbutton2.Location = new System.Drawing.Point(448, 444);
            this.Csignupbutton2.Name = "Csignupbutton2";
            this.Csignupbutton2.Size = new System.Drawing.Size(132, 63);
            this.Csignupbutton2.TabIndex = 5;
            this.Csignupbutton2.Text = "Sign up";
            this.Csignupbutton2.UseVisualStyleBackColor = false;
            this.Csignupbutton2.Click += new System.EventHandler(this.Csignupbutton2_Click);
            // 
            // CpasstextBox2
            // 
            this.CpasstextBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CpasstextBox2.Location = new System.Drawing.Point(341, 278);
            this.CpasstextBox2.Name = "CpasstextBox2";
            this.CpasstextBox2.PasswordChar = '*';
            this.CpasstextBox2.Size = new System.Drawing.Size(272, 30);
            this.CpasstextBox2.TabIndex = 3;
            this.CpasstextBox2.TextChanged += new System.EventHandler(this.CpasstextBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 272);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Screenshot_2025_09_16_203520___Copy;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Location = new System.Drawing.Point(23, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 63);
            this.button1.TabIndex = 8;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Clogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleTurquoise;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Screenshot_2025_09_16_211959___Copy4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1520, 830);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Name = "Clogin";
            this.Text = "Clogin";
            this.Load += new System.EventHandler(this.Clogin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox CutextBox1;
        private System.Windows.Forms.TextBox CpasstextBox2;
        private System.Windows.Forms.Button Clooginbutton1;
        private System.Windows.Forms.Button Csignupbutton2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}