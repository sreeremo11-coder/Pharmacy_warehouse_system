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
    public partial class view_purchase : Form
    {
        public view_purchase()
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
            string sql = "select * from Purchase where medid LIKE '" + txtsearch.Text + "%'";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;
        }

        private void btsearch_Click(object sender, EventArgs e)
        {
            get();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int y = 20;

            Font title = new Font("Arial", 16, FontStyle.Bold);
            Font header = new Font("Arial", 10, FontStyle.Bold);
            Font text = new Font("Arial", 10);

            // COMPANY HEADER
            e.Graphics.DrawString("PHARMACY WARE HOUSE", title, Brushes.Black, 200, y);
            y += 30;

            e.Graphics.DrawString("Address : Kachohalli A, Bangalore", text, Brushes.Black, 200, y);
            y += 20;

            e.Graphics.DrawString("Mobile : 1234567890", text, Brushes.Black, 200, y);
            y += 20;

            e.Graphics.DrawString("GST : XYZ", text, Brushes.Black, 200, y);
            y += 30;

            e.Graphics.DrawString("-------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // PURCHASE DETAILS
            e.Graphics.DrawString("Purchase Invoice : " + DG1.Rows[0].Cells["inv"].Value.ToString(), header, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Vendor : " + DG1.Rows[0].Cells["vendorname"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Date : " + DG1.Rows[0].Cells["invdate"].Value.ToString(), text, Brushes.Black, 20, y);
            y += 30;

            e.Graphics.DrawString("-------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // TABLE HEADER
            e.Graphics.DrawString("Medicine", header, Brushes.Black, 20, y);
            e.Graphics.DrawString("Qty", header, Brushes.Black, 200, y);
            e.Graphics.DrawString("Price", header, Brushes.Black, 260, y);
            e.Graphics.DrawString("GST", header, Brushes.Black, 340, y);
            e.Graphics.DrawString("Total", header, Brushes.Black, 420, y);

            y += 25;

            // TABLE DATA
            foreach (DataGridViewRow row in DG1.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["medname"].Value.ToString(), text, Brushes.Black, 20, y);
                e.Graphics.DrawString(row.Cells["qty"].Value.ToString(), text, Brushes.Black, 200, y);
                e.Graphics.DrawString(row.Cells["price"].Value.ToString(), text, Brushes.Black, 260, y);
                e.Graphics.DrawString(row.Cells["gst"].Value.ToString(), text, Brushes.Black, 340, y);
                e.Graphics.DrawString(row.Cells["total"].Value.ToString(), text, Brushes.Black, 420, y);

                y += 20;
            }

            y += 20;

            e.Graphics.DrawString("-------------------------------------------------------------", text, Brushes.Black, 0, y);
            y += 20;

            // TOTAL
            e.Graphics.DrawString("Grand Total : " + DG1.Rows[0].Cells["sth"].Value.ToString(), header, Brushes.Black, 20, y);
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += printDocument1_PrintPage;
            printDocument1.Print();
        }

        private void view_purchase_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-T5BTE7V\REMO37;Initial Catalog=phwarehouse;Integrated Security=true");
            con.Open();
            string sql = "select * from Purchase ";
            SqlDataAdapter adp = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            DG1.DataSource = dt;

        }
    }
}
