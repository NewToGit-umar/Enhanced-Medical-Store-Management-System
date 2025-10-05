using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Oracle.DataAccess.Client; 

namespace SQL
{
    public partial class Add_Medicine : Form
    {
        
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";


        public Add_Medicine()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddMedicines_Load(object sender, EventArgs e)
        {
            
        }

    
        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }

        private void ClearAddMedicineForm()
        {
            txtBox_Mid.Text = "";
            txtBox_name.Text = "";
            txtBox_price.Text = "";
            txtBox_stock.Text = "";
            txt_location.Text = "";
        }

        

        private void button_add_Click_1(object sender, EventArgs e)
        {
            // Defensive: Ensure controls are not null
            if (txtBox_Mid == null || txtBox_name == null || txtBox_price == null || txtBox_stock == null || txt_location == null)
            {
                ShowMessage("Form controls are not initialized.", "Error", MessageBoxIcon.Error);
                return;
            }

            string medID = txtBox_Mid.Text.Trim();
            string medName = txtBox_name.Text.Trim();
            string priceText = txtBox_price.Text.Trim();
            string stockText = txtBox_stock.Text.Trim();
            string location = txt_location.Text.Trim();

            if (string.IsNullOrWhiteSpace(medID))
            {
                ShowMessage("Please enter the Medicine ID.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(medName))
            {
                ShowMessage("Please enter the Medicine Name.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(stockText, out int stock) || stock < 0)
            {
                ShowMessage("Please enter a valid stock quantity (non-negative integer).", "Validation Error", MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                ShowMessage("Please enter a valid price (non-negative decimal).", "Validation Error", MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(location))
            {
                ShowMessage("Please enter the location of the medicine.", "Validation Error", MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();

                    string queryCheck = "SELECT COUNT(*) FROM medicines WHERE id = :med_id";
                    using (OracleCommand cmdCheck = new OracleCommand(queryCheck, conn))
                    {
                        cmdCheck.Parameters.Add(":med_id", OracleDbType.Int32).Value = int.Parse(medID);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            ShowMessage($"Medicine with the given ID '{medID}' already exists.", "Duplicate Entry", MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string queryInsert = "INSERT INTO medicines (id, name, price, stock, location) VALUES (:med_id, :name, :price, :stock, :location)";
                    using (OracleCommand cmdInsert = new OracleCommand(queryInsert, conn))
                    {
                        cmdInsert.Parameters.Add(":med_id", OracleDbType.Int32).Value = int.Parse(medID);
                        cmdInsert.Parameters.Add(":name", OracleDbType.Varchar2).Value = medName;
                        cmdInsert.Parameters.Add(":price", OracleDbType.Decimal).Value = price;
                        cmdInsert.Parameters.Add(":stock", OracleDbType.Int32).Value = stock;
                        cmdInsert.Parameters.Add(":location", OracleDbType.Varchar2).Value = location;

                        int rowsInserted = cmdInsert.ExecuteNonQuery();
                        if (rowsInserted > 0)
                        {
                            ShowMessage("Medicine added successfully!", "Success", MessageBoxIcon.Information);
                            ClearAddMedicineForm();
                        }
                        else
                        {
                            ShowMessage("Failed to add medicine. No rows were inserted.", "Insertion Error", MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("error_log.txt", DateTime.Now + " - Error in AddMedicine: " + ex.ToString() + Environment.NewLine);
                ShowMessage("An error occurred while adding the medicine:\n" + ex.Message, "Error", MessageBoxIcon.Error);
            }
        }

       

        private void txtBox_id_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Purchase_Medicines A = new Purchase_Medicines();
            A.StartPosition = FormStartPosition.CenterScreen;
            A.Show();
            
        }

        private void txt_location_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            History h = new History();
            h.Show();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label_quant_Click(object sender, EventArgs e)
        {

        }

        private void label_id_Click(object sender, EventArgs e)
        {

        }

        private void Add_Medicine_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin = new Admin_Use();
            admin.Show();
        }

        

        private void Add_Medicine_Load(object sender, EventArgs e)
        {

        }
    }
}
