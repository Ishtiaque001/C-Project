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
    public partial class Fiixingorder : Form
    {
        private string connectionString = "data source = SAKIF-HP\\SQLEXPRESS; database=project; integrated security=SSPI";
        int Cid;

        // Car problems list
        private string[] CarProblems = new string[]
        {
            "Engine Overheating",
            "Brake Failure",
            "Flat Tire / Puncture",
            "Battery Not Charging",
            "Air Conditioning Not Working",
            "Oil Leakage"
        };

        
        public Fiixingorder(int Cid)
        {
            InitializeComponent();
        
            comboBox1.DataSource = CarProblems;  // Load problems into ComboBox
            this.Cid = Cid;
        }

       private int GetOrderid(int Cid)
{
    int Orderid = -1;
    string query = "SELECT Orderid FROM Fixing_order WHERE Cid = @Cid";

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Cid", Cid);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Orderid = Convert.ToInt32(result);
                }
                else
                {
                    MessageBox.Show("No OrderID found for the given Customer ID.", "Info",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving OrderID: " + ex.Message);
            }
        }
    }
    return Orderid;
}
        private void Fiixingorder_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string problem = comboBox1.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(problem))
            {
                MessageBox.Show("Please select a problem.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Fixing cost using switch-case
            int cost = 0;
            switch (problem)
            {
                case "Engine Overheating":
                    cost = 5000;
                    break;
                case "Brake Failure":
                    cost = 3000;
                    break;
                case "Flat Tire / Puncture":
                    cost = 800;
                    break;
                case "Battery Not Charging":
                    cost = 2000;
                    break;
                case "Air Conditioning Not Working":
                    cost = 2500;
                    break;
                case "Oil Leakage":
                    cost = 1500;
                    break;
              
            }

            DateTime orderDate = DateTime.Now;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"INSERT INTO Fixing_order (Problem, Cost, Cid)
                                     VALUES (@Problem, @Cost, @Cid)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Problem", problem);
                        cmd.Parameters.AddWithValue("@Cost", cost);
                        cmd.Parameters.AddWithValue("@Cid", Cid);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Fixing order placed successfully!", "Order Taken",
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
            FTotal_price priceForm = new FTotal_price(problem, cost, Orderid,Cid.ToString());
            priceForm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor = Color.FromArgb(100,0,0,0);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order y = new Order(Cid);
            y.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
