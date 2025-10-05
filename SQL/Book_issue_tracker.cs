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
using Oracle.DataAccess.Types;


namespace SQL
{
    public partial class Book_issue_tracker: Form
    {
        public String quiz = "123";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=quiz;Password=123;";

        public Book_issue_tracker()
        {
            InitializeComponent();
        }

       
        public void load_book_id()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(ConnectionString))
                {
                    con.Open();
                    string query = "SELECT book_id FROM books";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            cbox_id.Items.Clear();
                            while (reader.Read())
                            {
                                cbox_id.Items.Add(reader["book_id"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading IDs: {ex.Message}");
            }
        }
        private void cbox_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbox_id.SelectedItem != null)
            {

                string selectedid = cbox_id.SelectedItem.ToString();

            }
        }

        private void btn_issue_Click(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();

            try
            {
                
                string stu_id = txt_stu_id.Text;
                string issue = txt_issue.ToString();
                string ret_date = txt_return.ToString();
                string book_id = cbox_id.Items.ToString();

                // Insert data into Oracle database
                if (txt_stu_id.Text == null || txt_issue.Text == null || txt_return.Text == null)
                {
                    MessageBox.Show("Please enter values first");
                }
                else
                {
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        string query = "INSERT INTO Issues (student_id,book_id,issue_date,due_date) VALUES (:stu_id, :book_id,:issue, :ret_date)";
                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(":student_id", OracleDbType.Varchar2).Value =stu_id ;
                            cmd.Parameters.Add(":book_id", OracleDbType.Varchar2).Value = book_id;
                            cmd.Parameters.Add(":issue", OracleDbType.Date).Value = issue;
                            cmd.Parameters.Add("ret_date", OracleDbType.Date).Value = ret_date;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data saved successfully!.");
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void Book_issue_tracker_Load(object sender, EventArgs e)
        {
            load_book_id();
        }
    }
}
