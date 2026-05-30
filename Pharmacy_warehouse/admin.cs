using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Pharmacy_warehouse
{
    public partial class admin : Form
    {
        dashboard dash = new dashboard();
        addusers add = new addusers();
        view vw = new view();
        profile pro = new profile();
        public admin()
        {
            InitializeComponent();
        }

        private void guna2Button2_MouseHover(object sender, EventArgs e)
        {
            btdash.BackColor = Color.White;
            btdash.ForeColor = Color.Black;
            btdash.AnimatedGIF = true;
        }

        private void btdash_MouseLeave(object sender, EventArgs e)
        {

            btdash.BackColor = Color.Gray;
            btdash.ForeColor = Color.White;
            btdash.AnimatedGIF = false;
        }

        private void btadd_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void btadd_MouseHover(object sender, EventArgs e)
        {
            btadd.BackColor = Color.White;
            btadd.ForeColor = Color.Black;
            btadd.AnimatedGIF = true;
        }

        private void btadd_MouseLeave(object sender, EventArgs e)
        {
            btadd.BackColor = Color.Gray;
            btadd.ForeColor = Color.White;
            btadd.AnimatedGIF = false;
        }

        private void btview_MouseHover(object sender, EventArgs e)
        {
            btview.BackColor = Color.White;
            btview.ForeColor = Color.Black;
            btview.AnimatedGIF = true;

        }

        private void btview_MouseLeave(object sender, EventArgs e)
        {
            btview.BackColor = Color.Gray;
            btview.ForeColor = Color.White;
            btview.AnimatedGIF = false;
        }

        private void btpro_MouseLeave(object sender, EventArgs e)
        {
            btpro.BackColor = Color.Gray;
            btpro.ForeColor = Color.White;
            btpro.AnimatedGIF = false;
        }

        private void btpro_MouseHover(object sender, EventArgs e)
        {
            btpro.BackColor = Color.White;
            btpro.ForeColor = Color.Black;
            btpro.AnimatedGIF = true;

        }

        private void btout_MouseHover(object sender, EventArgs e)
        {
            btout.BackColor = Color.White;
            btout.ForeColor = Color.Black;
            btout.AnimatedGIF = true;
        }

        private void btout_MouseLeave(object sender, EventArgs e)
        {
            btout.BackColor = Color.Gray;
            btout.ForeColor = Color.White;
            btout.AnimatedGIF = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btdash_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            panel3.Controls.Add(dash);
            dash.Dock = DockStyle.Fill;
        }

        private void btadd_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            panel3.Controls.Add(add);
            add.Dock = DockStyle.Fill;

        }

        private void btview_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            panel3.Controls.Add(vw);
            vw.Dock = DockStyle.Fill;
        }

        private void btpro_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            panel3.Controls.Add(pro);
            pro.Dock = DockStyle.Fill;
        }

        private void btout_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            this.Close();
            main_screen ms = new main_screen(); 
            ms.Show();
        }
    }
}
