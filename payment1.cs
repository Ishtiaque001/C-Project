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
    public partial class payment1 : Form
    {
        //  int service;
        string squery;
        public payment1(string cId, string orderId,int service)
        {

          
            InitializeComponent();

           
            string[] payType = new string[3];
            payType[0] = "Bkash";
            payType[1] = "Nogod";
            payType[2] = "Rocket";

            comboBox1.DataSource = payType;
            // this.service = service;
            if (service == 1)
            {
                squery = "SELECT Total_price FROM F_invoice WHERE Orderid = @Orderid";//total price from invoice_table
            }
            else
            {
                squery = "SELECT Total_price FROM Fixing_invoice WHERE Orderid = @Orderid";//total price from invoice_table
            }
            setPhone(cId);
            setPrice(orderId);



        }


        string connectionstring = "data source =SAKIF-HP\\SQLEXPRESS; database=project; integrated security =SSPI ";

        public void setPhone(string cId)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {

                string query = "SELECT phone FROM Csignup WHERE id = @id";// phone from customer table
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", cId);

                        connection.Open();
                        object result = command.ExecuteScalar();

                    if (result != null)
                    { label2.Text = result.ToString(); }
                    else {
                        MessageBox.Show("No such users found! \n Return to homepage and try again", "Exception Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        public void setPrice(string orderId)
        {
           
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {

                string query = squery;
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)
                    { label5.Text = result.ToString(); }
                    else
                    {
                        MessageBox.Show("No such users found! \n Return to homepage and try again", "Exception Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            payconfirm pc = new payconfirm();
            this.Hide();
            pc.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Show();
            payment p = new payment();
            p.Show(); 
        }
    }
}
