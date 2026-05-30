using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmacy_warehouse
{

    public partial class upmed1 : Form
    {
        public int addqty;
        string oldid;
        public upmed1()
        {
            InitializeComponent();
        }
        public void en()
        {
            txtmedname.Enabled = true;
            txtmedno.Enabled = true;
            guna2DateTimePicker1.Enabled = true;
            guna2DateTimePicker2.Enabled = true;
            guna2ComboBox1.Enabled = true;
            txtmedqt.Enabled = true;
            txtprice.Enabled = true;
            guna2GradientButton1.Enabled = true;
        }

        private void search_button_Click(object sender, EventArgs e)
        {
            oldid = txtmedid.Text;
            if (txtmedid.Text == "")
            {
                MessageBox.Show("Please enter medicine ID");
                return;

            }
            else
            {


                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
                con.Open();
                string name = "SELECT medid From addmed2 WHERE medid ='" + txtmedid.Text + "'";
                SqlCommand cmd = new SqlCommand(name, con);
                string med = Convert.ToString(cmd.ExecuteScalar());
                if (med == txtmedid.Text)
                {
                    en();
                    string str = "SELECT  medname, medno,medmanuf, typemed, expire, qty,price From addmed2 WHERE medid ='" + txtmedid.Text + "'";
                    SqlCommand cmd1 = new SqlCommand(str, con);
                    SqlDataReader dr = cmd1.ExecuteReader();
                    while (dr.Read())
                    {
                        string namemed = dr.GetString(0);
                        string medno = dr.GetString(1);
                        string manuf = dr.GetString(2);
                        string type = dr.GetString(3);
                        string ex = dr.GetString(4);
                        string qty = dr.GetString(5);
                        int price = dr.GetInt32(6);
                        txtmedname.Text = namemed;
                        txtmedno.Text = medno;
                        guna2DateTimePicker1.Text = manuf;
                        guna2ComboBox1.Text = type;
                        guna2DateTimePicker2.Text = ex;
                        txtmedqt.Text = qty;
                        txtprice.Text = Convert.ToString(price);

                        addqty = Convert.ToInt32(qty);
                    }
                    con.Close();
                }
                else
                {
                    MessageBox.Show("Invalid medicine number try again", "failed", MessageBoxButtons.OKCancel);
                }

            }
        }


        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            int c = addqty + Convert.ToInt32(addquantity.Text);

            string query = "UPDATE addmed2 SET medid='" + txtmedid.Text + "', medname='" + txtmedname.Text + "', medno='" + txtmedno.Text + "', medmanuf='" + guna2DateTimePicker1.Text + "', typemed='" + guna2ComboBox1.Text + "', expire='" + guna2DateTimePicker2.Text + "', qty='" + c + "', price='" + txtprice.Text + "' WHERE medid='" + oldid + "'";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.ExecuteScalar();

            MessageBox.Show("update successfull", "succes", MessageBoxButtons.OKCancel);


        }
        public void clr()
        {
            txtmedname.Clear();
            txtmedno.Clear();
            guna2ComboBox1.SelectedIndex = -1;
            guna2ComboBox1.Text = "";
            txtmedqt.Clear();
            txtprice.Clear();
            txtmedid.Clear();
        }
        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {

            clr();
        }

        private void addquantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void upmed1_Load(object sender, EventArgs e)
        {

        }
    }
}
