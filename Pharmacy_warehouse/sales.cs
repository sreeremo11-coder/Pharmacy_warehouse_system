using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{
    public partial class sales : Form
    {
        double price, dis, qty, total, tax;
        double qtyc, disc, taxc, totalc;

        public sales()
        {
            InitializeComponent();
            guna2TextBox11.Text = "INV2026-27/00";
            guna2TextBox23.Enabled = false;
            guna2TextBox11.Enabled = false;
            guna2TextBox9.Enabled = false;  


        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string query = "SELECT * FROM cusdt WHERE partyid = '" + guna2ComboBox1.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                guna2TextBox10.Text = dr["cusname"].ToString();
                guna2TextBox12.Text = dr["cusno"].ToString();
            }

            dr.Close();
            con.Close();


        }

        private void guna2GroupBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void sales_Load(object sender, EventArgs e)
        {
            SqlConnection con1 = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con1.Open();

            string query2 = "SELECT TOP 1 inv FROM sales ORDER BY CAST(RIGHT(inv,3) AS INT) DESC";
            SqlCommand cmd2 = new SqlCommand(query2, con1);

            object result = cmd2.ExecuteScalar();

            if (result != null)
            {
                string lastInv = result.ToString();
                string numPart = lastInv.Split('/')[1];
                int number = Convert.ToInt32(numPart);

                number++;

                guna2TextBox11.Text = "INV2026-27/" + number.ToString("D3");
            }
            else
            {
                guna2TextBox11.Text = "INV2026-27/001";
            }

            guna2TextBox11.ReadOnly = true;

            con1.Close();
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string query = "SELECT * FROM cusdt";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            guna2ComboBox1.Items.Clear();

            while (dr.Read())
            {
                guna2ComboBox1.Items.Add(dr["partyid"].ToString());

            }
            dr.Close();
            string query1 = "SELECT * FROM addmed2";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlDataReader dr1 = cmd1.ExecuteReader();

            guna2ComboBox2.Items.Clear();

            while (dr1.Read())
            {
                guna2ComboBox2.Items.Add(dr1["medid"].ToString());

            }
            con.Close();
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();

            string query = "SELECT * FROM addmed2 WHERE medid = '" + guna2ComboBox2.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                guna2TextBox4.Text = dr["medname"].ToString();
                guna2TextBox1.Text = dr["typemed"].ToString();
                guna2TextBox2.Text = dr["medmanuf"].ToString();
                guna2TextBox3.Text = dr["expire"].ToString();
                guna2TextBox23.Text = dr["qty"].ToString();
                guna2TextBox7.Text = dr["price"].ToString();
            }

            con.Close();
        }

        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {


        }

        private void guna2TextBox8_TextChanged(object sender, EventArgs e)
        {



        }

        private void guna2TextBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox7_TextChanged(object sender, EventArgs e)
        {
            price = Convert.ToDouble(guna2TextBox7.Text);
        }

        private void guna2TextBox9_Validating(object sender, CancelEventArgs e)
        {
        }

        private void guna2TextBox6_Leave(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void guna2TextBox5_Leave(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void guna2TextBox8_Leave(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            int stock = Convert.ToInt32(guna2TextBox23.Text);
            int sold = Convert.ToInt32(guna2TextBox6.Text);

            if (sold <= 0)
            {
                MessageBox.Show("Enter valid quantity");
            }
            else if (sold > stock)
            {
                MessageBox.Show("Not enough quantity in stock");
            }
            else
            {
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM sales WHERE inv='" + guna2TextBox11.Text + "' AND medid='" + guna2ComboBox2.Text + "'";
                SqlCommand check = new SqlCommand(checkQuery, con);

                int count = (int)check.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This medicine already added in this invoice");
                }
                else
                {
                    string name = "Insert into sales VALUES ('" + guna2ComboBox1.Text + "','" + guna2ComboBox2.Text + "','" + guna2TextBox4.Text + "','" + guna2TextBox1.Text + "','" + guna2TextBox2.Text + "','" + guna2TextBox3.Text + "','" + guna2TextBox7.Text + "','" + guna2TextBox6.Text + "','" + guna2TextBox23.Text + "','" + guna2TextBox5.Text + "','" + guna2TextBox10.Text + "','" + guna2TextBox12.Text + "','" + guna2TextBox8.Text + "','" + guna2TextBox9.Text + "','" + guna2DateTimePicker1.Text + "','" + guna2TextBox11.Text + "')";

                    SqlCommand cmd = new SqlCommand(name, con);
                    cmd.ExecuteNonQuery();

                    int newStock = stock - sold;

                    string query = "UPDATE addmed2 SET qty='" + newStock + "' WHERE medid='" + guna2ComboBox2.Text + "'";
                    SqlCommand cmd1 = new SqlCommand(query, con);
                    cmd1.ExecuteNonQuery();

                    MessageBox.Show("Data Has been saved successfully");
                    this.Hide();
                    sales s = new sales();
                    s.Show();
                }

                con.Close();
            }

        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void CalculateTotal()
        {
            double price = 0, qty = 0, dis = 0, tax = 0;

            double.TryParse(guna2TextBox7.Text, out price);
            double.TryParse(guna2TextBox6.Text, out qty);
            double.TryParse(guna2TextBox5.Text, out dis);
            double.TryParse(guna2TextBox8.Text, out tax);

            double subtotal = price * qty;

            double discountAmount = (subtotal * dis) / 100;
            double afterDiscount = subtotal - discountAmount;

            double taxAmount = (afterDiscount * tax) / 100;

            double finalTotal = afterDiscount + taxAmount;

            guna2TextBox9.Text = finalTotal.ToString("0.00");
        }

        private void guna2TextBox23_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
