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
using System.IO;
using System.Xml.Linq;

namespace SQL
{
    public partial class Signup: Form
    {

        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=umar;";

        public Signup()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btn_back_login_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login u = new Login();
            u.Show();
        }

        private void btn_slct_img_Click(object sender, EventArgs e)
        {
          

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.InitialDirectory = @"C:\Users\Public\Pictures";
              
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    picBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    picBox.Image = new Bitmap(openFileDialog.FileName);
                }
            }
        }

        public void clear()
        {
            txt_name.Text = "";
            txt_pass.Text = "";
            txt_contact.Text = "";
            age.Text = "";
            picBox.Image = null;
        }
        private void picBox_Click(object sender, EventArgs e)
        {

        }

        private void btn_signup_Click(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();

                try
                {
                   
                    string name =  txt_name.Text;
                    string password = txt_pass.Text;
                    string Age = age.Text;
                    string contact = txt_contact.Text;

                    
                    byte[] imageData = null;
                    if (picBox.Image != null)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            picBox.Image.Save(ms, picBox.Image.RawFormat);
                            imageData = ms.ToArray();
                        }
                    }

                
                if (txt_name.Text == null || txt_pass.Text == null|| picBox.Image == null||age.Text == null || txt_contact.Text == null)
                {
                    MessageBox.Show("Please enter values first");
                }
                else
                {
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        string query = "INSERT INTO Users (Username, Password, Image,Age,Contact) VALUES (:Name, :Password, :Image,:Age,:Contact)";
                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(":Name", OracleDbType.Varchar2).Value = name;
                            cmd.Parameters.Add(":Password", OracleDbType.Varchar2).Value = password;
                            cmd.Parameters.Add(":Image", OracleDbType.Blob).Value = imageData;
                            cmd.Parameters.Add(":Age", OracleDbType.NChar).Value = Age;
                            cmd.Parameters.Add("Contact", OracleDbType.NChar).Value = contact;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data saved successfully!. Now Login to Use System.");
                    clear();
                }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }

        private void Signup_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void age_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbl_password_Click(object sender, EventArgs e)
        {
                
        }
    }

    }


