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
    public partial class Alogin : Form
    {
        public Alogin()
        {
            InitializeComponent();
        }
        
        private void Clooginbutton1_Click(object sender, EventArgs e)
        {
            string username = AtextBox1.Text.Trim();
            string password = AtextBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Enter username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string connectionstring = "Data Source=SAKIF-HP\\SQLEXPRESS;Initial Catalog=project;Integrated Security=SSPI";
            string query = "SELECT COUNT(*) FROM admin WHERE username = @u AND password = @p";

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@u", username);
                    command.Parameters.AddWithValue("@p", password);

                    connection.Open();

                    int count = (int)command.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Log In succesful", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        AdminDashboard o1 = new AdminDashboard(username);
                        o1.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or passowrd, Try agian", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void SpasstextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void SutextBox1_TextChanged(object sender, EventArgs e)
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
