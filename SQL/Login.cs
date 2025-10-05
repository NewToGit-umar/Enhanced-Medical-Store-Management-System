using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;


namespace SQL
{
    public partial class Login: Form
    {
        public String Parmacy = "umar";
         public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Login_Load(object sender, EventArgs e)
        {


        }
        private void button1_Click(object sender, EventArgs e)
        {
           
            try
            {

                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                String query = $"select * from users where username = '{txtBox_name.Text}'";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();

                if (txtBox_name.Text == "" || txtBox_password.Text == "")
                {
                    MessageBox.Show("Please enter values first");
                }
                else if (txtBox_name.Text == "admin" && txtBox_password.Text == "123")
                {
                    this.Hide();
                    Purchase_Medicines pm = new Purchase_Medicines("admin");
                    pm.Show();
                    // Or, if you want to show admin panel first, add a button there to open sales:
                    // Admin_Use admin_Use = new Admin_Use();
                    // admin_Use.Show();
                }
                else if (!(reader.HasRows))
                {

                    MessageBox.Show("Username not found");
                }
                else
                {
                    while (reader.Read())
                    {

                        if (reader["Password"].ToString() == txtBox_password.Text)
                        {

                            
                            
                                string username = txtBox_name.Text; 

                                this.Hide();
                                Purchase_Medicines a = new Purchase_Medicines(username);
                                a.Show();
                            
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Username or Password");
                        }
                    }
                }

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        private void cBox_pass_CheckedChanged(object sender, EventArgs e)
        {
            if (cBox_pass.Checked)
            {
                txtBox_password.UseSystemPasswordChar = false;
            }
            else
            {
                txtBox_password.UseSystemPasswordChar = true;
                
            }
        }

        private void btn_register_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Signup s = new Signup();
            s.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // ... your login validation code ...
            string currentUsername = txtUsername.Text.Trim();
            // If login is successful:
            Admin_Use admin_Use = new Admin_Use();
            admin_Use.Show();
            Purchase_Medicines pm = new Purchase_Medicines();
            pm.loggedInUsername = currentUsername;
            pm.Show();
            this.Hide();
        }
    }
}
