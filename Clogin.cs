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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_Project
{
    public partial class Clogin : Form
    {
        public Clogin()
        {
            InitializeComponent();
        }
        private int GetCustomerID(string username)
        {
            int customerId = -1; // Default if not found
            string connectionString = "data source = SAKIF-HP\\SQLEXPRESS; database=project; integrated security=SSPI";
            string query = "SELECT id FROM Csignup WHERE username = @username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            customerId = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error retrieving CustomerID: " + ex.Message);
                    }
                }
            }

            return customerId;
        }
        private void Clogin_Load(object sender, EventArgs e)
        {

        }

        private void Csignupbutton2_Click(object sender, EventArgs e)

        {
            this.Hide();
            Csignup csignup = new Csignup();
            csignup.Show();
        }

        private void Clooginbutton1_Click(object sender, EventArgs e)
        {
            string username = CutextBox1.Text;
            string password = CpasstextBox2.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string connectionString = "data source = SAKIF-HP\\SQLEXPRESS; database=project; integrated security=SSPI";
            string query = "SELECT COUNT(*) FROM Csignup WHERE username = @username AND password COLLATE SQL_Latin1_General_CP1_CS_AS = @password";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Order order = new Order(GetCustomerID(username));
                        order.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Name or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void CpasstextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void CutextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor = Color.FromArgb(70, 255, 255, 255);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
               Welcome welcome = new Welcome();
            welcome.Show();
        }
    }
}
