using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{

    public partial class adduser1 : Form

    {
        public adduser1()
        {
            InitializeComponent();
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            string no = txtph.Text;
            Regex reg = new Regex(@"^[0-9]{10}$");
            Match match = reg.Match(no);
            phmsg.Visible = false;
            if (match.Success)
            {

                phmsg.Visible = true;
                phmsg.ForeColor = Color.Green;
                phmsg.Text = "Correct";


            }
            else
            {
                phmsg.Visible = true;
                phmsg.ForeColor = Color.Red;
                phmsg.Text = "Not correct";
            }
        }

        private void txtun_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();

            // check duplicate first
            string checkQuery = "SELECT COUNT(*) FROM adduser1 WHERE usn='" + txtun.Text + "'";
            SqlCommand check = new SqlCommand(checkQuery, con);

            int count = (int)check.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("This username  already exist");
            }
            else
            {
                string name = "Insert into adduser1 VALUES ('" + boxcombo.Text + "','" + txtnm.Text + "','" + guna2DateTimePicker1.Text + "','" + txtph.Text + "','" + txtem.Text + "','" + txtun.Text + "','" + txtpas.Text + "','" + txtconpass.Text + "' )";
                SqlCommand cmd = new SqlCommand(name, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Has been saved successfully", "Success", MessageBoxButtons.OKCancel);

                con.Close();
            }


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

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {
            string no = txtem.Text;
            Regex reg = new Regex(@"[^@\s]+@[^@\s]+\.[^@\s]+$");
            Match match = reg.Match(no);
            if (match.Success)
            {
                emailmsg.Visible = true;
                emailmsg.ForeColor = Color.Green;
                emailmsg.Text = "Email format Correct";
            }
            else
            {
                emailmsg.Visible = true;
                emailmsg.ForeColor = Color.Red;
                emailmsg.Text = "Email Format Not correct";
            }
        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtconpass_Leave(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtnm.Text))
            {
                this.errorProvider3.SetError(this.txtnm, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider3.SetError(this.txtnm, null);
            }
        }

        private void checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (txtpas.UseSystemPasswordChar == true && txtconpass.UseSystemPasswordChar == true)
            {
                txtpas.UseSystemPasswordChar = false;
                txtconpass.UseSystemPasswordChar = false;
            }
            else
            {
                txtpas.UseSystemPasswordChar = true;
                txtconpass.UseSystemPasswordChar = true;
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            txtconpass.Clear();
            txtnm.Clear();
            txtun.Clear();
            txtpas.Clear();
            txtph.Clear();
            txtem.Clear();
            boxcombo.SelectedIndex = -1;
            boxcombo.Text = "";

        }

        private void emailmsg_Click(object sender, EventArgs e)
        {

        }

        private void adduser1_Load(object sender, EventArgs e)
        {

        }

        private void boxcombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtconpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtconpass_Validating(object sender, CancelEventArgs e)
        {
            if (txtpas.Text == txtconpass.Text)
            {
                this.errorProvider4.SetError(this.txtconpass, null);
            }
            else
            {
                this.errorProvider4.SetError(this.txtconpass, "password not matching");
                txtconpass.Clear();
                txtpas.Clear();
                txtpas.Focus();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}