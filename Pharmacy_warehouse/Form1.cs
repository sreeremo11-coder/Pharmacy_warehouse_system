using System.Security.Policy;

namespace Pharmacy_warehouse
{
    public partial class main_screen : Form
    {
        string role = login_admin.userrole;
        public main_screen()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void viToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            View1 vw = new View1();
            vw.ShowDialog();
            this.Show();

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dashboard1cs dash = new dashboard1cs();
            dash.ShowDialog();
            this.Show();


        }

        private void addUserToolStripMenuItem1_Click(object sender, EventArgs e)
        {
          
            adduser1 add = new adduser1();
            add.ShowDialog();
            this.Show();
        }

        private void profileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            profile1 pro = new profile1();
            pro.ShowDialog();
            this.Show();

        }

        private void updateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            login_admin log = new login_admin();
            log.Show();
        }

        private void addMedicinceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            addmed1 am = new addmed1();
            am.ShowDialog();
            this.Show();
        }

        private void main_screen_Load(object sender, EventArgs e)
        {
            label2.Text = role;
            if (login_admin.userrole == "Admin")
            {
                toolStripMenuItem1.Enabled = true;

            }
            else
            {
                toolStripMenuItem1.Enabled = false;
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
          
            upmed1 upm = new upmed1();
            upm.ShowDialog();
            this.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            login_admin log = new login_admin();
            log.Show();

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            
            viewmed1 vwm = new viewmed1();
            vwm.ShowDialog();
            this.Show();
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            sales sl = new sales();
            sl.ShowDialog();
            this.Show();
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Purchasecs pur = new Purchasecs();
            pur.ShowDialog();
            this.Show();
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewmed1 srh = new viewmed1();
            srh.ShowDialog();
            this.Show();
        }

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            
            vendor_reg srh = new vendor_reg();
            srh.ShowDialog();
            this.Show();

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            
            customer cus = new customer();
            cus.ShowDialog();
            this.Show();
        }

        private void viewSalesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            view_sales vs = new view_sales();
            vs.ShowDialog();
            this.Show();
        }

        private void viewPurchaseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            view_purchase vs = new view_purchase();
            vs.ShowDialog();
            this.Show();

        }
    }
}
