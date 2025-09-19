using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class payment2 : Form
    {
        //string orderId;
        string squery;
        public payment2(string orderId,int service)
        {
            //this.orderId = orderId;
            InitializeComponent();
                   //label6.Text = string.Empty; //database connection here
            if (service == 1)
            {
                squery = "SELECT Total_price FROM F_invoice WHERE Orderid = @Orderid";//total price from invoice_table
            }
            else
            {
                squery = "SELECT Total_price FROM Fixing_invoice WHERE Orderid = @Orderid";//total price from invoice_table
            }
            setPrice(orderId);

        }
        string connectionstring = "data source =SAKIF-HP\\SQLEXPRESS; database=project; integrated security =SSPI ";

        public void setPrice(string orderId)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {

                string query = squery;
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Orderid", orderId);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)
                    { label6.Text = result.ToString(); }
                    else
                    {
                        MessageBox.Show("No such users found! \n Return to homepage and try again", "Exception Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor= Color.FromArgb(80,255,255,255);
        }

        private void payment2_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            payconfirm pc = new payconfirm();
            this.Hide();
            pc.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
