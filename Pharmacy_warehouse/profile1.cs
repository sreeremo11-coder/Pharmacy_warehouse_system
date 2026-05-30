using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmacy_warehouse
{
    public partial class profile1 : Form
    {
        public profile1()
        {
            InitializeComponent();
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2ComboBox1.Text))
            {
                this.errorProvider1.SetError(this.guna2ComboBox1, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider1.SetError(this.guna2ComboBox1, null);
            }
        }

        private void guna2TextBox1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.guna2TextBox1.Text))
            {
                this.errorProvider2.SetError(this.guna2TextBox1, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider2.SetError(this.guna2TextBox1, null);
            }
        }

        private void guna2TextBox2_Validating(object sender, CancelEventArgs e)
        {


        }

        private void guna2TextBox3_Validating(object sender, CancelEventArgs e)
        {

        }

        private void guna2TextBox5_Validating(object sender, CancelEventArgs e)
        {
            if (guna2TextBox4.Text == guna2TextBox5.Text)
            {
                this.errorProvider3.SetError(this.guna2TextBox5, null);
            }
            else
            {
                this.errorProvider3.SetError(this.guna2TextBox5, "password not matching");
                guna2TextBox5.Clear();
                guna2TextBox4.Clear();
                guna2TextBox4.Focus();
            }
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            string no = guna2TextBox2.Text;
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

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {
            string no = guna2TextBox3.Text;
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

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2TextBox4.UseSystemPasswordChar == true && guna2TextBox5.UseSystemPasswordChar == true)
            {
                guna2TextBox4.UseSystemPasswordChar = false;
                guna2TextBox5.UseSystemPasswordChar = false;
            }
            else
            {
                guna2TextBox4.UseSystemPasswordChar = true;
                guna2TextBox5.UseSystemPasswordChar = true;
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            guna2ComboBox1.SelectedIndex = -1;
            guna2ComboBox1.Text = "";
            guna2TextBox1.Clear();
            guna2TextBox2.Clear();
            guna2TextBox4.Clear();
            guna2TextBox3.Clear();
            guna2TextBox5.Clear();
            visif();
        }
        public void visi()
        {
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true; label6.Visible = true;
            label7.Visible = true;
            phmsg.Visible = true;
            emailmsg.Visible = true;
            guna2ComboBox1.Visible = true;
            guna2TextBox1.Visible = true;
            guna2DateTimePicker1.Visible = true;
            guna2TextBox2.Visible = true;
            guna2TextBox3.Visible = true;
            guna2TextBox4.Visible = true;
            guna2TextBox5.Visible = true;
            guna2Button1.Visible = true;
            guna2Button2.Visible = true;
            guna2CheckBox1.Visible = true;
        }
        public void clr()
        {
            guna2ComboBox1.SelectedIndex = -1;
            guna2ComboBox1.Text = "";
            guna2TextBox1.Clear();

            guna2TextBox2.Clear();
            guna2TextBox3.Clear();
            guna2TextBox4.Clear();
            guna2TextBox5.Clear();

        }
        public void visif()
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false; label6.Visible = false;
            label7.Visible = false;
            phmsg.Visible = false;
            emailmsg.Visible = false;
            guna2ComboBox1.Visible = false;
            guna2TextBox1.Visible = false;
            guna2DateTimePicker1.Visible = false;
            guna2TextBox2.Visible = false;
            guna2TextBox3.Visible = false;
            guna2TextBox4.Visible = false;
            guna2TextBox5.Visible = false;
            guna2Button1.Visible = false;
            guna2Button2.Visible = false;
            guna2CheckBox1.Visible = false;
        }
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string name = "SELECT usn From adduser1 WHERE usn ='" + txtun.Text + "'";
            SqlCommand cmd = new SqlCommand(name, con);
            string user = Convert.ToString(cmd.ExecuteScalar());
            if (user == txtun.Text)
            {
                visi();

                string str = "SELECT userrole, name1, dob, mob, em, usn From adduser1 WHERE usn ='" + txtun.Text + "'";
                SqlCommand cmd1 = new SqlCommand(str, con);
                SqlDataReader dr = cmd1.ExecuteReader();
                while (dr.Read())
                {
                    string role = dr.GetString(0);
                    string name2 = dr.GetString(1);
                    string dob = dr.GetString(2);
                    string mob = dr.GetString(3);
                    string email = dr.GetString(4);
                    guna2ComboBox1.Text = role;
                    guna2TextBox1.Text = name2;
                    guna2DateTimePicker1.Text = dob;
                    guna2TextBox2.Text = mob;
                    guna2TextBox3.Text = email;


                }
                con.Close();

            }
            else
            {
                MessageBox.Show("Recheck the username❌❌", "failed", MessageBoxButtons.OKCancel);
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (guna2TextBox4.Text == "" || guna2TextBox5.Text == "")
            {
                MessageBox.Show("Please enter  password correctly");
                return;

            }
            else
            {
                if (guna2TextBox4.Text == guna2TextBox5.Text)
                {
                    this.errorProvider3.SetError(this.guna2TextBox5, null);
                    SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
                    con.Open();
                    string role = "UPDATE adduser1 SET userrole = '" + guna2ComboBox1.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string name1 = "UPDATE adduser1 SET name1 = '" + guna2TextBox1.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string dob = "UPDATE adduser1 SET dob = '" + guna2DateTimePicker1.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string mob = "UPDATE adduser1 SET mob = '" + guna2TextBox2.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string em = "UPDATE adduser1 SET em = '" + guna2TextBox3.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string pas = "UPDATE adduser1 SET password1 = '" + guna2TextBox4.Text + "' WHERE usn = '" + txtun.Text + "'";
                    string cpas = "UPDATE adduser1 SET conpassword = '" + guna2TextBox5.Text + "' WHERE usn = '" + txtun.Text + "'";
                    SqlCommand cmd = new SqlCommand(role, con);
                    SqlCommand cmd1 = new SqlCommand(name1, con);
                    SqlCommand cmd2 = new SqlCommand(dob, con);
                    SqlCommand cmd3 = new SqlCommand(mob, con);
                    SqlCommand cmd4 = new SqlCommand(em, con);
                    SqlCommand cmd5 = new SqlCommand(pas, con);
                    SqlCommand cmd6 = new SqlCommand(cpas, con);
                    cmd.ExecuteScalar();
                    cmd1.ExecuteScalar();
                    cmd2.ExecuteScalar();
                    cmd3.ExecuteScalar();
                    cmd4.ExecuteScalar();
                    cmd5.ExecuteScalar();
                    cmd6.ExecuteScalar();
                    MessageBox.Show("update successfull", "succes", MessageBoxButtons.OKCancel);
                }
                else
                {
                    MessageBox.Show("update unsuccessfull", "failed", MessageBoxButtons.OKCancel);
                    clr();


                }
            }
        }

        private void profile1_Load(object sender, EventArgs e)
        {

        }
    }
}
