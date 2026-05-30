using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmacy_warehouse
{
    public partial class login_admin : Form
    {

        public static String userrole;
        public login_admin()
        {
            InitializeComponent();
        }

        private void login_admin_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (txtpas.UseSystemPasswordChar == true)
            {
                txtpas.UseSystemPasswordChar = false;

            }
            else
            {
                txtpas.UseSystemPasswordChar = true;

            }
        }

        private void txtun_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtun_Leave(object sender, EventArgs e)
        {

        }

        private void txtun_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(this.txtun.Text))
            {
                this.errorProvider1.SetError(this.txtun, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider1.SetError(this.txtun, null);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            txtun.Clear();
            txtpas.Clear();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (txtun.Text == "" || txtpas.Text == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string name = "SELECT usn From adduser1 WHERE usn ='" + txtun.Text + "'";
            SqlCommand cmd = new SqlCommand(name, con);
            string user = Convert.ToString(cmd.ExecuteScalar());
            string name1 = "SELECT password1 FROM adduser1 WHERE password1 ='" + txtpas.Text + "'";
            SqlCommand cmd1 = new SqlCommand(name1, con);
            string pass = Convert.ToString(cmd1.ExecuteScalar());
            string name2 = "SELECT userrole FROM adduser1 WHERE usn ='" + txtun.Text + "'";
            SqlCommand cmd2 = new SqlCommand(name2, con);
            string userrl = Convert.ToString(cmd2.ExecuteScalar());

            if (user == txtun.Text && pass == txtpas.Text)
            {
                MessageBox.Show("login  successful", "Success", MessageBoxButtons.OKCancel);
                this.Hide();
                userrole = userrl;
                main_screen main = new main_screen();
                main.ShowDialog();



            }

            else
            {

                MessageBox.Show("login  failed", "failed", MessageBoxButtons.OKCancel);
            }
            con.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            adduser1 add = new adduser1();
            add.ShowDialog();
            this.Show();
            
            
            
        }
    }
}

