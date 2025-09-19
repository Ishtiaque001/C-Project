using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_Project
{
    public partial class Fuelorder : Form
    {
        private string connectionString = "data source = SAKIF-HP\\SQLEXPRESS; database=project; integrated security=SSPI";
      
        int Cid;
      
        public Fuelorder(int Cid)
        {

            InitializeComponent();
            string[] Fuel_type = new string[4];
            Fuel_type[0] = "Octane";
            Fuel_type[1] = "Diesel";
            Fuel_type[2] = "Petrol";
       
            comboBox1.DataSource = Fuel_type;
             this.Cid  = Cid;
       
        }
        private int GetOrderid(int Cid)
        {
            int Orderid = -1; // Default if not found
            string connectionString = "data source = SAKIF-HP\\SQLEXPRESS; database=project; integrated security=SSPI";
            string query = "SELECT Orderid FROM F_order WHERE Cid = @Cid";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Cid", Cid);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            Orderid = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error retrieving CustomerID: " + ex.Message);
                    }
                }
            }

            return Orderid;
        }

        private void Fuelorder_Load(object sender, EventArgs e)
        {

        }
      
        private void button1_Click(object sender, EventArgs e)
        {
          
            string quantityText = textBox2.Text;
            string type = comboBox1.SelectedItem.ToString();
           

            if (string.IsNullOrWhiteSpace(quantityText) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(quantityText, out int quantity))
            {
                MessageBox.Show("Quantity must be a number.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime orderDate = DateTime.Now;


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"INSERT INTO F_order (Type, Quantity,Cid)
                                     VALUES (@Type, @Quantity,@Cid)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Type", type);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Cid",Cid);
                   
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Going for Payment !", "Order Taken",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
             
                }
                this.Hide();

            int Orderid = GetOrderid(Cid);
            Total_price priceForm = new Total_price(type, quantity, Orderid, Cid);
               priceForm.Show();
               

            }
        
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
           
        
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order o = new Order(Cid);
            o.Show();
        }
    }
}
