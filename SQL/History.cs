using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace SQL
{
    public partial class History : Form
    {
        public string Parmacy = "umar";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        // Class-level DataTable to store history data
        DataTable dtHistory;

        public History()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Load all history when the form loads
        private void History_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        // Loads all history records into the DataGridView and stores the data in dtHistory
        private void LoadHistory()
        {
            string query = "SELECT * FROM history";
            using (OracleConnection connection = new OracleConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    OracleDataAdapter adapter = new OracleDataAdapter(query, connection);
                    dtHistory = new DataTable();
                    adapter.Fill(dtHistory);
                    dgv_hist.DataSource = dtHistory;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        // Event handler for the search button click to filter history based on username
       
            
        // Goes back to Admin_Use form when closing
        private void History_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin = new Admin_Use();
            admin.Show();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_search_Click_1(object sender, EventArgs e)
        {
            string searchUsername = txt_search.Text.Trim();
            if (string.IsNullOrEmpty(searchUsername))
            {
                MessageBox.Show("Please enter a username to search.");
                return;
            }

            try
            {
                
                DataView dv = new DataView(dtHistory);
                dv.RowFilter = "username LIKE '%" + searchUsername.ToUpper() + "%'";
                dgv_hist.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching purchase history: " + ex.Message);
            }
        }

    }
}

