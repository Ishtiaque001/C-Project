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
    public partial class payment : Form
    {
        string cId, orderId;
        int service;
        public payment()
        {
            InitializeComponent();
            
        }
        public payment(string cId, string orderId,int service)
        {
            InitializeComponent();
            this.cId = cId;
            this.orderId = orderId;
            this.service = service;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            payment1 p = new payment1(cId,orderId,service);
            this.Hide();
            p.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            payment2 p = new payment2(orderId,service);
            this.Hide();
            p.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            FTotal_price l  = new FTotal_price();
            l.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            payment3 p = new payment3();
            this.Hide();
            p.Show();
        }       

    }
}
