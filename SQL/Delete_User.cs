using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SQL
{
    public partial class Delete_User: Form
    {
        public string Pharmacy = "umar";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";
        Image a;
        public Delete_User()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public void Delete_User_Load()
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            
                
                string selectedUser = list_users.SelectedItem.ToString();

                try
                {
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();

                        
                        string query = "SELECT image FROM users WHERE username = :userName";

                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter("userName", selectedUser));

                            object result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                
                                byte[] imageData = (byte[])result;
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    pic_user.Image = Image.FromStream(ms);
                               
                                }
                            }
                            else
                            {
                                
                                pic_user.Image = null;
                                MessageBox.Show("No image found for the selected user.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show($"An error occurred while retrieving the image: {ex.Message}");
                }
            }
        
    



private void Delete_User_Load(object sender, EventArgs e)
        {

            try
            {
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT Username FROM Users where username != 'admin'";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            list_users.Items.Clear();
                            while (reader.Read())
                            {
                                list_users.Items.Add(reader["Username"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading Users: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
                
                if (list_users.SelectedItem == null)
                {
                    MessageBox.Show("Please select a user to delete.");
                    return;
                }

                
                string selectedUser = list_users.SelectedItem.ToString();

                try
                {
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();


                        string query = "DELETE FROM users WHERE username = :userName";

                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter("userName", selectedUser));

                            
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("User deleted successfully.");
                                
                                list_users.Items.Remove(selectedUser);
                            }
                            else
                            {
                                MessageBox.Show("No user found with the selected name.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show($"An error occurred while deleting the user: {ex.Message}");
                }
            }

        private void Delete_User_FormClosing(object sender, FormClosingEventArgs e)
        {
            Admin_Use admin_Use = new Admin_Use();
            admin_Use.Show();
        }
    }
    }




    
