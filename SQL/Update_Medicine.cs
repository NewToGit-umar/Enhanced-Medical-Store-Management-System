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
using Oracle.DataAccess.Types;
using System.IO;
using System.Xml.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SQL
{

    public partial class Update_Medicine: Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        public Update_Medicine()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void clearincreaseform()
        {
            list_medicines.Text = "";
            textBox7.Text = "";
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
        private void btn_update_Click(object sender, EventArgs e)
        {
            string increaseQuantityText = textBox7.Text.Trim();

            if (string.IsNullOrEmpty(list_medicines.Text))
            {
                ShowMessage("Please enter the Medicine Name for increasing stock.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(increaseQuantityText, out int increaseQuantity) || increaseQuantity <= 0)
            {
                ShowMessage("Please enter a valid positive quantity to increase.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();

                    string queryCheck = "SELECT stock FROM medicines WHERE name = :list_medicines";
                    int currentStock = 0;
                    using (OracleCommand cmdCheck = new OracleCommand(queryCheck, conn))
                    {
                        cmdCheck.Parameters.Add(new OracleParameter("list_medicines", list_medicines.Text.Trim()));
                        object result = cmdCheck.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            currentStock = Convert.ToInt32(result);
                        }
                        else
                        {
                            ShowMessage("Medicine not found with Name: " + list_medicines.Text, "Error", MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string queryUpdate = "UPDATE medicines SET stock = stock + :increaseQuantity " +
                                        "WHERE name = :list_medicines";
                    using (OracleCommand cmdUpdate = new OracleCommand(queryUpdate, conn))
                    {
                        cmdUpdate.Parameters.Add(new OracleParameter("increaseQuantity", increaseQuantity));
                        cmdUpdate.Parameters.Add(new OracleParameter("list_medicines", list_medicines.Text.Trim()));
                        int rowsAffected = cmdUpdate.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            ShowMessage($"Stock increased successfully!\nNew stock: {currentStock + increaseQuantity}", "Success", MessageBoxIcon.Information);
                            clearincreaseform();                   
                        }
                        else
                        {
                            ShowMessage("Failed to update stock.", "Error", MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("error_log.txt", DateTime.Now + " - Error in IncreaseStock: " + ex.ToString() + Environment.NewLine);
                ShowMessage("An error occurred while increasing stock. Please try again later.", "Error", MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Update_Medicine_Load(object sender, EventArgs e)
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

        private void Update_Medicine_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin = new Admin_Use();
            admin.Show();
        }
    }
    }

