using System;
using System.Data;
using System.Data.OracleClient; 
using System.Drawing;
using System.Windows.Forms;

namespace SQL
{
    public partial class All_Users : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        DataTable dt;

        public All_Users()
        {
            InitializeComponent();
            dt = new DataTable();
            dt.Columns.Add("Name");
            dt.Columns.Add("Age");
            dt.Columns.Add("Contact");
            user_icon.BackColor = Color.Transparent;
            this.BackColor = Color.Cyan;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void All_Users_Load(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();

                   
                    string query = "SELECT username, age, contact FROM users ";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable usersTable = new DataTable();
                            adapter.Fill(usersTable);

                            
                            dgv_user.DataSource = usersTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"An error occurred while loading users: {ex.Message}");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void All_Users_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin_Use = new Admin_Use();
            admin_Use.Show();
        }
    }
}
