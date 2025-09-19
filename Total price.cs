using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Total_price : Form
    {
        private string Type;
        private int quantity;
        private decimal totalPrice;

        private string connectionString =
            "Data Source=SAKIF-HP\\SQLEXPRESS;Initial Catalog=project;Integrated Security=SSPI";
        public Total_price()
        {
            InitializeComponent();
        }
        private void Total_price_Load(object sender, EventArgs e)
        {

        }

        int Cid;
        int Orderid;
         
        public Total_price(string type, int qty, int Orderid,int Cid)
        {

            InitializeComponent();
            Type = type;
            quantity = qty;
            CalculatePrice();
            this.Cid = Cid;
            this.Orderid = Orderid;
          
        }
        private void CalculatePrice()
        {
            decimal pricePerLiter = 0;

            switch (Type)
            {
                case "Octane":
                    pricePerLiter = 130;
                    break;
                case "Diesel":
                    pricePerLiter = 110;
                    break;
                case "Petrol":
                    pricePerLiter = 120;
                    break;
            }

            totalPrice = quantity * pricePerLiter;
            label2.Text = totalPrice.ToString();
            var date0 = DateTime.Now;
            label4.Text = date0.ToString();



        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var date0 = DateTime.Now;
            SaveOrderToDatabase(Type, quantity, totalPrice, date0);
            this.Hide();
            payment p = new payment(Cid.ToString(), Orderid.ToString(),1);
            p.Show();
        }
        private void SaveOrderToDatabase(string type, int qty, decimal total, DateTime orderDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"INSERT INTO F_invoice ( Orderid,Total_price, Order_date) 
                             VALUES (@Orderid, @TotalPrice, @OrderDate)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Orderid",Orderid);
                        cmd.Parameters.AddWithValue("@TotalPrice", total);
                        cmd.Parameters.AddWithValue("@OrderDate", orderDate);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Order saved successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order order =  new Order();
            order.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor = Color.FromArgb(70, 255, 255, 255);
        }
    }
}
