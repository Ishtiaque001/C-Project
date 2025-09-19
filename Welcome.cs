using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Cbutton_Click(object sender, EventArgs e)
        {

          
       
        

            this.Hide();
           Clogin clogin = new Clogin();
            clogin.Show();
        }

       

        private void Adminbutton3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Adminbutton3.BackColor = Color.FromArgb(100,0,0,0);    
            Alogin alogin = new Alogin();
            alogin.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {    
            panel1.BackColor = Color.FromArgb(100, 0, 0, 0);

        }
    }
}
