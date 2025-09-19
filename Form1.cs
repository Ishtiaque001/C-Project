using Final_Project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Start();
        }
        void Start() {
            this.Close();

            Welcome w = new Welcome();
            w.Show();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
