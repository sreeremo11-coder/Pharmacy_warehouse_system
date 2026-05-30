using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{
    public partial class addmed1 : Form
    {

        public addmed1()
        {
            InitializeComponent();

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM addmed2 WHERE medid='" + txtmedid.Text + "' AND medno='" + txtmedno.Text + "'";
                SqlCommand check = new SqlCommand(checkQuery, con);

                int count = (int)check.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This medicine already added in this database plz update if u want to make any changes ");
                }
                else
                {
                    string name = "Insert into addmed2 VALUES ('" + txtmedid.Text + "','" + txtmedname.Text + "','" + txtmedno.Text + "','" + guna2DateTimePicker1.Text + "','" + types12.Text + "','" + guna2DateTimePicker2.Text + "','" + txtmedqt.Text + "','" + txtprice.Text + "' )";
                    SqlCommand cmd = new SqlCommand(name, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Has been saved successfully", "Success", MessageBoxButtons.OKCancel);

                    con.Close();
                }
        }

        

        private void addmed1_Load(object sender, EventArgs e)
        {

        }

        private void txtmedid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtmedid_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtmedid.Text))
            {
                this.errorProvider1.SetError(this.txtmedid, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider1.SetError(this.txtmedid, null);
            }
        }

        private void txtmedname_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtmedname.Text))
            {
                this.errorProvider2.SetError(this.txtmedname, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider2.SetError(this.txtmedname, null);
            }
        }

        private void txtmedno_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtmedno.Text))
            {
                this.errorProvider3.SetError(this.txtmedno, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider3.SetError(this.txtmedno, null);
            }
        }

        private void types12_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void types12_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.types12.Text))
            {
                this.errorProvider4.SetError(this.types12, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider4.SetError(this.types12, null);
            }
        }

        private void txtmedqt_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtmedqt.Text))
            {
                this.errorProvider5.SetError(this.txtmedqt, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider5.SetError(this.txtmedqt, null);
            }
        }

        private void txtprice_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtprice.Text))
            {
                this.errorProvider6.SetError(this.txtprice, "This Field Shoudn't be Empty");
                e.Cancel = true;
            }
            else
            {
                this.errorProvider6.SetError(this.txtprice, null);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            txtmedid.Clear();
            txtmedname.Clear(); 
            txtmedno.Clear();
            txtmedqt.Clear();
            txtprice.Clear();
            types12.SelectedIndex = -1;
            types12.Text = "";
        }
    }
}
