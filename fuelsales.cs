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
    public partial class fuelsales : Form
    {
        string username;
        public fuelsales(string user)
        {
            InitializeComponent();

            string query1 = "SELECT * FROM F_order";
            string query2 = "SELECT * FROM F_invoice";
            showdata1(query1);
            showdata2(query2);
            username = user;
        }
        string connectionstring = "data source =SAKIF-HP\\SQLEXPRESS; database=project; integrated security =SSPI ";

        private void showdata1(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void showdata2(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView2.DataSource = table;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)//delete1 button
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get id from the selected row
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Orderid"].Value);

                // Ask for confirmation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this data entry?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    // Delete from database
                    string query = "DELETE FROM F_order WHERE Orderid = @id";
                    using (SqlConnection connection = new SqlConnection(connectionstring))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", id);

                            connection.Open();

                            int rows = command.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Data deleted succesfully",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Select data row before deleting",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }

                            showdata1("SELECT * FROM F_order");
                        }
                    }
                }
                else { return; }
            }
            else
            {
                MessageBox.Show("Please select an entry to delete.");
            }
        }

        private void button3_Click(object sender, EventArgs e)//delete2 button
        {

            if (dataGridView2.SelectedRows.Count > 0)
            {
                // Get id from the selected row
                int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["Invoice_id"].Value);

                // Ask for confirmation
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this data entry?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    // Delete from database
                    string query = "DELETE FROM F_invoice WHERE Invoice_id = @id";
                    using (SqlConnection connection = new SqlConnection(connectionstring))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", id);

                            connection.Open();

                            int rows = command.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Data deleted succesfully",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Select data row before deleting",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }

                            showdata2("SELECT * from F_invoice");
                        }
                    }
                }
                else { return; }
            }
            else
            {
                MessageBox.Show("Please select an entry to delete.");
            }
        }


        private void button2_Click(object sender, EventArgs e)//return button
        {
            this.Hide();
            AdminDashboard a = new AdminDashboard(username);
            a.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
