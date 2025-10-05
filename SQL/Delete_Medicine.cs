using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace SQL
{
    public partial class Delete_Medicine: Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        public Delete_Medicine()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
           
            string medicineName = list_medicines.Text;

            if (string.IsNullOrWhiteSpace(medicineName))
            {
                MessageBox.Show("Please select a medicine to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{medicineName}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                

                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM medicines WHERE name = :name";
                        OracleCommand cmd = new OracleCommand(query, conn);
                        cmd.Parameters.Add(new OracleParameter("name", medicineName));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Medicine deleted successfully.");
                            list_medicines.Items.Remove(medicineName);
                        }
                        else
                        {
                            MessageBox.Show("No record found with the selected medicine name.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        

        private void list_medicines_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Delete_Medicine_Load(object sender, EventArgs e)
        {
            
            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT name FROM medicines";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            list_medicines.Items.Clear();
                            while (reader.Read())
                            {
                                list_medicines.Items.Add(reader["name"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading medicines: {ex.Message}");
            }
        }

        private void Delete_Medicine_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin = new Admin_Use();
            admin.Show();
        }
    }
}
    

