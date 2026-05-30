using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{
    public partial class view_sales : Form
    {
        public view_sales()
        {
            InitializeComponent();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            get();
        }
        public void get()
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from sales where inv LIKE '" + txtsearch.Text + "%'";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        }

        private void btsearch_Click(object sender, EventArgs e)
        {
            get();
        }

        private void view_sales_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from sales ";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
           
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += printDocument1_PrintPage; 
            printDocument1.Print();
        }

        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            int y = 20;

            Font title = new Font("Arial", 16, FontStyle.Bold);
            Font header = new Font("Arial", 10, FontStyle.Bold);
            Font text = new Font("Arial", 10);

            // COMPANY DETAILS
            e.Graphics.DrawString("PHARMACY WARE HOUSE", title, Brushes.Black, 200, y);
            y += 30;

            e.Graphics.DrawString("Address : Kachohalli A, Bangalore", text, Brushes.Black, 200, y);
            y += 20;

            e.Graphics.DrawString("Mobile : 1234567890", text, Brushes.Black, 200, y);
            y += 20;

            e.Graphics.DrawString("GST : XYZ", text, Brushes.Black, 200, y);
            y += 30;

            e.Graphics.DrawString("---------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // INVOICE DETAILS
            e.Graphics.DrawString("Invoice No : " + DG1.Rows[0].Cells["inv"].Value.ToString(), header, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Customer : " + DG1.Rows[0].Cells["cusname"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Contact : " + DG1.Rows[0].Cells["coname"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Date : " + DG1.Rows[0].Cells["invdate"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 30;

            e.Graphics.DrawString("---------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // TABLE HEADER
            e.Graphics.DrawString("Medicine", header, Brushes.Black, 20, y);
            e.Graphics.DrawString("Qty", header, Brushes.Black, 250, y);
            e.Graphics.DrawString("Price", header, Brushes.Black, 320, y);
            e.Graphics.DrawString("Total", header, Brushes.Black, 420, y);

            y += 25;

            // MEDICINE DATA
            foreach (DataGridViewRow row in DG1.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["medname"].Value.ToString(), text, Brushes.Black, 20, y);
                e.Graphics.DrawString(row.Cells["qty"].Value.ToString(), text, Brushes.Black, 250, y);
                e.Graphics.DrawString(row.Cells["price"].Value.ToString(), text, Brushes.Black, 320, y);
                e.Graphics.DrawString(row.Cells["total"].Value.ToString(), text, Brushes.Black, 420, y);

                y += 20;
            }

            y += 20;

            e.Graphics.DrawString("---------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // TAX & TOTAL
            e.Graphics.DrawString("Discount : " + DG1.Rows[0].Cells["dis"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Tax : " + DG1.Rows[0].Cells["tax"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Grand Total : " + DG1.Rows[0].Cells["total"].Value.ToString(), header, Brushes.Black, 20, y);
        }
    }
}
