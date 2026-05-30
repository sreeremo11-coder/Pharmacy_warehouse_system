using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{
    public partial class vendor_reg : Form
    {
        public vendor_reg()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2TextBox1.Text))
            {
                this.errorProvider1.SetError(this.guna2TextBox1, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider1.SetError(this.guna2TextBox1, null);
            }
        }

        private void guna2TextBox2_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2TextBox2.Text))
            {
                this.errorProvider2.SetError(this.guna2TextBox2, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider2.SetError(this.guna2TextBox2, null);
            }
        }

        private void guna2TextBox3_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2TextBox3.Text))
            {
                this.errorProvider3.SetError(this.guna2TextBox3, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider3.SetError(this.guna2TextBox3, null);
            }
        }

        private void guna2TextBox4_Validating(object sender, CancelEventArgs e)
        {

        }

        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
        {
            ValidateEmail();

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {
            string no = guna2TextBox4.Text;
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

        private void guna2TextBox5_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2TextBox5.Text))
            {
                this.errorProvider5.SetError(this.guna2TextBox5, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider5.SetError(this.guna2TextBox5, null);
            }
        }

        private void guna2TextBox6_Validating(object sender, CancelEventArgs e)
        {

        }
        private void ValidateEmail()
        {
            string email = guna2TextBox6.Text.Trim();   // ⭐ VERY IMPORTANT

            if (string.IsNullOrWhiteSpace(email))
            {
                emailmsg.Visible = true;
                emailmsg.ForeColor = Color.Red;
                emailmsg.Text = "Email cannot be empty";
                return;
            }

            try
            {
                var mail = new System.Net.Mail.MailAddress(email);

                emailmsg.Visible = true;
                emailmsg.ForeColor = Color.Green;
                emailmsg.Text = "Email format is Correct";
            }
            catch
            {
                emailmsg.Visible = true;
                emailmsg.ForeColor = Color.Red;
                emailmsg.Text = "Email format is Not Correct";
            }
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (guna2TextBox1.Text == "" || guna2TextBox2.Text == "" || guna2TextBox3.Text == "" || guna2TextBox4.Text == "" || guna2TextBox5.Text == "" || guna2TextBox6.Text == "")
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OKCancel);
            }
            else
            {


                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
                con.Open();
                // check duplicate first
                string checkQuery = "SELECT COUNT(*) FROM vendordetails WHERE cusid='" + guna2TextBox1.Text + "'";
                SqlCommand check = new SqlCommand(checkQuery, con);

                int count = (int)check.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This vendor id already exist");
                }
                else
                {
                    string name = "Insert into vendordetails VALUES ('" + guna2TextBox1.Text + "','" + guna2TextBox2.Text + "','" + guna2TextBox3.Text + "','" + guna2TextBox4.Text + "','" + guna2TextBox5.Text + "','" + guna2TextBox6.Text + "' )";
                    SqlCommand cmd = new SqlCommand(name, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Has been saved successfully", "Success", MessageBoxButtons.OKCancel);

                    con.Close();
                }
            }
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Clear();
            guna2TextBox2.Clear();
            guna2TextBox3.Clear();
            guna2TextBox4.Clear();
            guna2TextBox5.Clear();
            guna2TextBox6.Clear();
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void vendor_reg_Load(object sender, EventArgs e)
        {

        }
    }
}
