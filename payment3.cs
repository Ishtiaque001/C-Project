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
    public partial class payment3 : Form
    {
        public payment3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            payconfirm pc = new payconfirm();
            this.Hide();
            pc.Show();
        }
    }
}
