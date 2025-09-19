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
    public partial class AdminDashboard : Form
    {
        
        string username;
        public AdminDashboard(string user)
        {
            InitializeComponent();
            label2.Text = user;
            username = user;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you wish to Log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) {
                this.Hide();
                Alogin f1 = new Alogin();
                f1.Show();
                this.Close();
            }
            else {
                return;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerDashboard customerDashboard = new CustomerDashboard(username);
            customerDashboard.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            fuelsales sd = new fuelsales(username);
            sd.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ServiceSales sd = new ServiceSales(username);
            sd.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
