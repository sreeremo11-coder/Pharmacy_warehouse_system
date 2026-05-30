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
    public partial class viewmed1 : Form
    {
        public viewmed1()
        {
            InitializeComponent();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from addmed2 where medname LIKE '" + txtsearch.Text + "%'";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from addmed2 where medno LIKE '" + txtsearch.Text + "%'";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        }

        private void viewmed1_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from addmed2 ";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        
    }
    }
}
