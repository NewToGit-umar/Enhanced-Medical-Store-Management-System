using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQL
{
    public partial class Admin_Use: Form
    {
        public Admin_Use()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            
            Add_Medicine a = new Add_Medicine();
                a.Show();
        }

        private void Admin_Use_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Update_Medicine d = new Update_Medicine();
            d.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Delete_Medicine a = new Delete_Medicine();
            a.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            All_Users a = new All_Users();
            a.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Delete_User d = new Delete_User();
            d.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            History h = new History();
            h.Show();
        }

        private void Admin_Use_FormClosing(object sender, FormClosingEventArgs e)
        {

            Login login = new Login();
            login.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }
    }
}
