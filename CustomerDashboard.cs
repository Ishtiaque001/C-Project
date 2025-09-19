using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Final_Project
{
    public partial class CustomerDashboard : Form
    {
        string username;
        public CustomerDashboard(string user){
            InitializeComponent();

            string query = "SELECT * FROM Csignup";
            showdata(query);
            username = user;
        }
        string connectionstring = "data source =SAKIF-HP\\SQLEXPRESS; database=project; integrated security =SSPI ";

        private void showdata(string query) {
            using (SqlConnection connection = new SqlConnection(connectionstring)){
                using (SqlCommand command = new SqlCommand(query, connection)){
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView1.DataSource = table;

                }
            }
        }

        

        private void button1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get CustomerID from the selected row
                int customerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                // Ask for confirmation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this customer?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    // Delete from database
                    string query = "DELETE FROM Csignup WHERE id = @id";
                    using (SqlConnection connection = new SqlConnection(connectionstring)) {
                        using (SqlCommand command = new SqlCommand(query, connection)){
                            command.Parameters.AddWithValue("@id", customerId);

                            connection.Open();

                            int rows= command.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Customer Data deleted succesfully",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            else {
                                MessageBox.Show("Select data row before deleting",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }

                            showdata("SELECT * FROM Csignup");
                        }
                    }
                }
                else{ return; }
            }
            else
            {
                MessageBox.Show("Please select a customer to delete.");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard a = new AdminDashboard(username);
            a.Show();
        }
    }
}
