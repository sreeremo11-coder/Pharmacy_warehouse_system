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
    public partial class Purchasecs : Form
    {
        double price, dis, qty, total, tax;
        public Purchasecs()
        {
            InitializeComponent();
            guna2TextBox11.Text = "INV2026-27/00";
            guna2TextBox11.Enabled = false;
            guna2TextBox9.Enabled = false;
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {
        }

        private void Purchasecs_Load(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string query = "SELECT * FROM vendordetails";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            guna2ComboBox1.Items.Clear();

            while (dr.Read())
            {
                guna2ComboBox1.Items.Add(dr["cusid"].ToString());

            }
            dr.Close();
            string query1 = "SELECT * FROM addmed2";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlDataReader dr1 = cmd1.ExecuteReader();

            guna2ComboBox3.Items.Clear();

            while (dr1.Read())
            {
                guna2ComboBox3.Items.Add(dr1["medid"].ToString());

            }
            con.Close();
            SqlConnection con1 = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con1.Open();

            string query2 = "SELECT TOP 1 inv FROM purchase ORDER BY inv DESC";
            SqlCommand cmd2 = new SqlCommand(query2, con1);

            object result = cmd2.ExecuteScalar();

            if (result != null)
            {
                string lastInv = result.ToString();

                string numPart = lastInv.Split('/')[1]; // safer
                int number = Convert.ToInt32(numPart);

                number++;

                guna2TextBox11.Text = "INV2026-27/" + number.ToString("D3");
            }
            else
            {
                guna2TextBox11.Text = "INV2026-27/001";
            }

            con1.Close();
        }

        private void guna2GroupBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string query = "SELECT * FROM vendordetails WHERE cusid = '" + guna2ComboBox1.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                guna2TextBox10.Text = dr["name1"].ToString();
                guna2TextBox12.Text = dr["company"].ToString();
            }

            dr.Close();
            con.Close();
        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string query = "SELECT * FROM addmed2 WHERE medid = '" + guna2ComboBox3.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                guna2TextBox4.Text = dr["medname"].ToString();
                types12.Text = dr["typemed"].ToString();
                guna2DateTimePicker2.Value = Convert.ToDateTime(dr["medmanuf"]);
                guna2DateTimePicker3.Value = Convert.ToDateTime(dr["expire"]);
                guna2TextBox1.Text = dr["qty"].ToString();
                guna2TextBox3.Text = dr["price"].ToString();

            }

            dr.Close();
            con.Close();
        }

        private void guna2TextBox6_Leave(object sender, EventArgs e)
        {
            CalculateTotal();

        }

        private void guna2TextBox5_Leave(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void guna2TextBox2_Leave(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton3_Click_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();

            // check duplicate first
            string checkQuery = "SELECT COUNT(*) FROM purchase WHERE inv='" + guna2TextBox11.Text + "' AND medid='" + guna2ComboBox3.Text + "'";
            SqlCommand check = new SqlCommand(checkQuery, con);

            int count = (int)check.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("This medicine already added in this invoice");
            }
            else
            {
               
                string name = "Insert into purchase VALUES ('" + guna2DateTimePicker1.Text + "','" + guna2TextBox11.Text + "','" + guna2ComboBox1.Text + "','" + guna2ComboBox3.Text + "','" + guna2TextBox10.Text + "','" + guna2TextBox4.Text + "','" + types12.Text + "','" + guna2DateTimePicker2.Text + "','" + guna2DateTimePicker3.Text + "','" + guna2TextBox6.Text + "','" + guna2TextBox5.Text + "','" + guna2TextBox2.Text + "','" + guna2TextBox3.Text + "','" + guna2TextBox1.Text + "','" + guna2TextBox9.Text + "','" + guna2TextBox12.Text + "')";

                SqlCommand cmd = new SqlCommand(name, con);
                cmd.ExecuteNonQuery();

                double c = Convert.ToInt32(guna2TextBox6.Text) + Convert.ToInt32(guna2TextBox1.Text);

                string query = "UPDATE addmed2 SET qty='" + c + "' WHERE medid='" + guna2ComboBox3.Text + "'";
                SqlCommand cmd1 = new SqlCommand(query, con);
                cmd1.ExecuteNonQuery();

                MessageBox.Show("Saved successfully", "success", MessageBoxButtons.OKCancel);
                this.Hide();
                Purchasecs p = new Purchasecs();    
                p.Show();
            }

            con.Close();
        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }
        public void CalculateTotal()
        {
            double price = 0, qty = 0, dis = 0, tax = 0;

            double.TryParse(guna2TextBox3.Text, out price);
            double.TryParse(guna2TextBox6.Text, out qty);
            double.TryParse(guna2TextBox5.Text, out dis);
            double.TryParse(guna2TextBox2.Text, out tax);

            double subtotal = price * qty;

            double discountAmount = (subtotal * dis) / 100;
            double afterDiscount = subtotal - discountAmount;

            double taxAmount = (afterDiscount * tax) / 100;

            double finalTotal = afterDiscount + taxAmount;

            guna2TextBox9.Text = finalTotal.ToString("0.00");
        }
    }
}
