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
    public partial class FTotal_price : Form
    {
        private string Problem;
        private decimal totalPrice;
        private int Orderid;
        private string Cid;
       // private string Orderdate;
        private int Cost;

        string connectionString = "data source =SAKIF-HP\\SQLEXPRESS; database=project; integrated security =SSPI ";


        public FTotal_price()
        {
            InitializeComponent();
        }


        private void FTotal_price_Load(object sender, EventArgs e)
        {
        }

        public FTotal_price(string problem,int Cost, int Orderid,string Cid)
        {
            InitializeComponent();
            Problem = problem;
            this.Orderid = Orderid;
            this.Cid = Cid;
           
            this.Cost = Cost;
            CalculatePrice();
        }
        private void CalculatePrice()
        {
            // Fixing cost calculation with switch-case
            switch (Problem)
            {
                case "Engine Overheating":
                    totalPrice = 5000;
                    break;
                case "Brake Failure":
                    totalPrice = 3000;
                    break;
                case "Flat Tire / Puncture":
                    totalPrice = 800;
                    break;
                case "Battery Not Charging":
                    totalPrice = 2000;
                    break;
                case "Air Conditioning Not Working":
                    totalPrice = 2500;
                    break;
                case "Oil Leakage":
                    totalPrice = 1500;
                    break;
                default:
                    totalPrice = 1000; // Default fallback
                    break;
            }

            // Show results in labels
            label2.Text = totalPrice.ToString();
            var date0 = DateTime.Now;
            label4.Text = date0.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void SaveOrderToDatabase(int Orderid, decimal total, string orderDate)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"INSERT INTO Fixing_invoice (Orderid, Total_price, Order_date) 
                                     VALUES (@Orderid, @TotalPrice, @OrderDate)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Orderid", Orderid);
                        cmd.Parameters.AddWithValue("@TotalPrice", total);
                        cmd.Parameters.AddWithValue("@OrderDate", orderDate);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Fixing invoice saved successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var date0 = DateTime.Now;
           // Orderdate = date0.ToString();
            SaveOrderToDatabase(Orderid, totalPrice, date0.ToString());
            this.Hide();
            payment p = new payment(Cid.ToString(), Orderid.ToString(),2);
            p.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {  
            this.Hide();
            Fiixingorder fu = new Fiixingorder(6);
            fu.Show();


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            panel1.BackColor = Color.FromArgb(70, 255, 255, 255);
        }
    }
 }





