using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace SQL
{
    public partial class Purchase_Medicines : Form
    {
        public string Pharmacy = "umar";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";
        private string loggedInUsername;
        DataTable dt;

        public Purchase_Medicines(string username)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.loggedInUsername = username;
            dt = new DataTable();
            dt.Columns.Add("Name");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Price");
        }
        public Purchase_Medicines()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            dt = new DataTable();
            dt.Columns.Add("Name");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Price");
        }

        private void Purchase_Medicines_Load(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void LoadMedicines()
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

        private void list_medicines_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (list_medicines.SelectedItem != null)
            {
                // list_medicines.SelectedIndex = 0;
                string selectedMedicine = list_medicines.SelectedItem.ToString();
                ShowMedicineStock(selectedMedicine);
                ShowLocation(selectedMedicine);
            }

        }

        private void ShowLocation(string medicineName)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT location FROM medicines WHERE name = :name";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", medicineName));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string location = result.ToString();
                            lbl_locat.Text = $"Location: {location}";
                        }
                        else
                        {
                            lbl_locat.Text = "Location: N/A";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while fetching location: {ex.Message}");
            }
        }

        private void ShowMedicineStock(string medicineName)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT stock FROM medicines WHERE name = :name";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", medicineName));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            int stock = Convert.ToInt32(result);
                            label_stock.Text = $"Stock: {stock}";
                        }
                        else
                        {
                            label_stock.Text = "Stock: N/A";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while fetching stock: {ex.Message}");
            }
        }
        public int GenerateUniqueId(OracleConnection conn)
        {
            string query = "SELECT history_seq.NEXTVAL FROM DUAL"; 
            using (OracleCommand cmd = new OracleCommand(query, conn))
            {
                object result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        private void button_increase_Click(object sender, EventArgs e)
        {
            // Defensive: Ensure dt is initialized
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("Name");
                dt.Columns.Add("Quantity");
                dt.Columns.Add("Price");
            }

            // Defensive: Ensure loggedInUsername is set
            if (string.IsNullOrWhiteSpace(loggedInUsername))
            {
                MessageBox.Show("User is not logged in. Cannot record sale history.", "Error", MessageBoxIcon.Error);
                return;
            }

            if (list_medicines.SelectedItem == null)
            {
                MessageBox.Show("Please select a medicine.");
                return;
            }

            string selectedMedicine = list_medicines.SelectedItem.ToString();

            if (!int.TryParse(txtBox_quantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid numeric quantity.");
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();

                    string queryPrice = "SELECT price FROM medicines WHERE name = :name";
                    using (OracleCommand priceCmd = new OracleCommand(queryPrice, conn))
                    {
                        priceCmd.Parameters.Add(new OracleParameter("name", selectedMedicine));
                        object priceResult = priceCmd.ExecuteScalar();
                        if (priceResult != null)
                        {
                            decimal price = Convert.ToDecimal(priceResult);
                            decimal totalPrice = price * quantity;

                            dgv_medicines.DataSource = dt;
                            dt.Rows.Add(selectedMedicine, quantity, totalPrice);
                            // Ensure selectedMedicine is string, quantity is int, totalPrice is decimal

                            string insertHistoryQuery = "INSERT INTO history (username, m_name, P_date, price) VALUES (:username, :m_name, :P_date, :price)";
                            using (OracleCommand insertCmd = new OracleCommand(insertHistoryQuery, conn))
                            {
                                DateTime purchaseDate = DateTime.Now;

                                insertCmd.Parameters.Add(new OracleParameter("username", loggedInUsername));
                                insertCmd.Parameters.Add(new OracleParameter("m_name", selectedMedicine));
                                insertCmd.Parameters.Add(new OracleParameter("P_date", purchaseDate));
                                insertCmd.Parameters.Add(new OracleParameter("price", totalPrice));

                                int historyRowsAffected = insertCmd.ExecuteNonQuery();
                                if (historyRowsAffected > 0)
                                {
                                    string updateStockQuery = "UPDATE medicines SET stock = stock - :quantity WHERE name = :name";
                                    using (OracleCommand updateCmd = new OracleCommand(updateStockQuery, conn))
                                    {
                                        updateCmd.Parameters.Add(new OracleParameter("quantity", quantity));
                                        updateCmd.Parameters.Add(new OracleParameter("name", selectedMedicine));
                                        updateCmd.ExecuteNonQuery();
                                    }

                                    MessageBox.Show($"Medicine '{selectedMedicine}' added successfully!");
                                }
                                else
                                {
                                    MessageBox.Show("Error: Failed to insert purchase details into history.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error: Could not retrieve medicine price.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the medicine: {ex.Message}");
            }
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            this.Hide();
            Add_Medicine a = new Add_Medicine();
            a.Show();
        }

        private void richtxt_bill_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void lbl_locat_Click(object sender, EventArgs e)
        {

        }

        private void Purchase_Medicines_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login login = new Login();
            login.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void btn_bill_Click(object sender, EventArgs e)
        {
            
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No medicines have been added to the purchase list.");
                return;
            }

            decimal grandTotal = 0;
            System.Text.StringBuilder billBuilder = new System.Text.StringBuilder();

            
            billBuilder.AppendLine("-------------------------------------");
            billBuilder.AppendLine("          Trust Pharmacy       ");
            billBuilder.AppendLine("-------------------------------------");
            billBuilder.AppendLine($"Date: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
            billBuilder.AppendLine("-------------------------------------");
            billBuilder.AppendLine("Medicine Name  Quantity  Price (Rs)");
            billBuilder.AppendLine("-------------------------------------");

            
            foreach (DataRow row in dt.Rows)
            {
                string medName = row["Name"].ToString();
                int qty = Convert.ToInt32(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                billBuilder.AppendLine($"{medName}\t{qty}\t{price}");
                grandTotal += price;
            }

            
            billBuilder.AppendLine("-------------------------------------");
            billBuilder.AppendLine($"Total Price: {grandTotal} Rs");
            billBuilder.AppendLine("-------------------------------------");
            billBuilder.AppendLine("Thank you for your purchase!");
            billBuilder.AppendLine("-------------------------------------");

            
            richtxt_bill.Text = billBuilder.ToString();
            richtxt_bill.Visible = true; 



        }

        public void OpenPurchaseMedicines(string currentUsername)
        {
            Purchase_Medicines pm = new Purchase_Medicines();
            pm.loggedInUsername = currentUsername;
            pm.Show();
        }
    }
}

