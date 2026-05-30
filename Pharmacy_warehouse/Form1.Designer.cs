namespace Pharmacy_warehouse
{
    partial class main_screen
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(main_screen));
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            addUserToolStripMenuItem1 = new ToolStripMenuItem();
            viToolStripMenuItem = new ToolStripMenuItem();
            profileToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            fileToolStripMenuItem = new ToolStripMenuItem();
            addMedicinceToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem = new ToolStripMenuItem();
            purchaseToolStripMenuItem = new ToolStripMenuItem();
            viewSalesHistoryToolStripMenuItem = new ToolStripMenuItem();
            viewPurchaseHistoryToolStripMenuItem = new ToolStripMenuItem();
            searchToolStripMenuItem = new ToolStripMenuItem();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            label1 = new Label();
            label2 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.BackgroundImage = (Image)resources.GetObject("menuStrip1.BackgroundImage");
            menuStrip1.Font = new Font("Segoe Script", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, fileToolStripMenuItem, toolsToolStripMenuItem, searchToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(10, 3, 0, 3);
            menuStrip1.Size = new Size(1755, 41);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.BackColor = Color.Transparent;
            toolStripMenuItem1.BackgroundImage = (Image)resources.GetObject("toolStripMenuItem1.BackgroundImage");
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { dashboardToolStripMenuItem, addUserToolStripMenuItem1, viToolStripMenuItem, profileToolStripMenuItem, logoutToolStripMenuItem });
            toolStripMenuItem1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            toolStripMenuItem1.Image = (Image)resources.GetObject("toolStripMenuItem1.Image");
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 35);
            toolStripMenuItem1.Text = "Administrator";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.BackColor = Color.Transparent;
            dashboardToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("dashboardToolStripMenuItem.BackgroundImage");
            dashboardToolStripMenuItem.Image = (Image)resources.GetObject("dashboardToolStripMenuItem.Image");
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new Size(224, 36);
            dashboardToolStripMenuItem.Text = "Dashboard";
            dashboardToolStripMenuItem.Click += dashboardToolStripMenuItem_Click;
            // 
            // addUserToolStripMenuItem1
            // 
            addUserToolStripMenuItem1.BackColor = Color.Transparent;
            addUserToolStripMenuItem1.BackgroundImage = (Image)resources.GetObject("addUserToolStripMenuItem1.BackgroundImage");
            addUserToolStripMenuItem1.Image = (Image)resources.GetObject("addUserToolStripMenuItem1.Image");
            addUserToolStripMenuItem1.Name = "addUserToolStripMenuItem1";
            addUserToolStripMenuItem1.Size = new Size(224, 36);
            addUserToolStripMenuItem1.Text = "Add User";
            addUserToolStripMenuItem1.Click += addUserToolStripMenuItem1_Click;
            // 
            // viToolStripMenuItem
            // 
            viToolStripMenuItem.BackColor = Color.Transparent;
            viToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("viToolStripMenuItem.BackgroundImage");
            viToolStripMenuItem.Image = (Image)resources.GetObject("viToolStripMenuItem.Image");
            viToolStripMenuItem.Name = "viToolStripMenuItem";
            viToolStripMenuItem.Size = new Size(224, 36);
            viToolStripMenuItem.Text = "View User";
            viToolStripMenuItem.Click += viToolStripMenuItem_Click;
            // 
            // profileToolStripMenuItem
            // 
            profileToolStripMenuItem.BackColor = Color.Transparent;
            profileToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("profileToolStripMenuItem.BackgroundImage");
            profileToolStripMenuItem.Image = (Image)resources.GetObject("profileToolStripMenuItem.Image");
            profileToolStripMenuItem.Name = "profileToolStripMenuItem";
            profileToolStripMenuItem.Size = new Size(224, 36);
            profileToolStripMenuItem.Text = "Update";
            profileToolStripMenuItem.Click += profileToolStripMenuItem_Click;
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.BackColor = Color.Transparent;
            logoutToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("logoutToolStripMenuItem.BackgroundImage");
            logoutToolStripMenuItem.Image = (Image)resources.GetObject("logoutToolStripMenuItem.Image");
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(224, 36);
            logoutToolStripMenuItem.Text = "logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.BackColor = Color.Transparent;
            fileToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("fileToolStripMenuItem.BackgroundImage");
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addMedicinceToolStripMenuItem, toolStripMenuItem3, toolStripMenuItem2, toolStripMenuItem4, exitToolStripMenuItem });
            fileToolStripMenuItem.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic);
            fileToolStripMenuItem.Image = (Image)resources.GetObject("fileToolStripMenuItem.Image");
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(86, 35);
            fileToolStripMenuItem.Text = "File";
            // 
            // addMedicinceToolStripMenuItem
            // 
            addMedicinceToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("addMedicinceToolStripMenuItem.BackgroundImage");
            addMedicinceToolStripMenuItem.Image = (Image)resources.GetObject("addMedicinceToolStripMenuItem.Image");
            addMedicinceToolStripMenuItem.Name = "addMedicinceToolStripMenuItem";
            addMedicinceToolStripMenuItem.Size = new Size(276, 36);
            addMedicinceToolStripMenuItem.Text = "Add Medicince";
            addMedicinceToolStripMenuItem.Click += addMedicinceToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.BackgroundImage = (Image)resources.GetObject("toolStripMenuItem3.BackgroundImage");
            toolStripMenuItem3.Image = (Image)resources.GetObject("toolStripMenuItem3.Image");
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(276, 36);
            toolStripMenuItem3.Text = "Update Medicine";
            toolStripMenuItem3.Click += toolStripMenuItem3_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.BackColor = Color.Transparent;
            toolStripMenuItem2.BackgroundImage = (Image)resources.GetObject("toolStripMenuItem2.BackgroundImage");
            toolStripMenuItem2.Image = (Image)resources.GetObject("toolStripMenuItem2.Image");
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(276, 36);
            toolStripMenuItem2.Text = "Add Vendor";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click_1;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.BackgroundImage = (Image)resources.GetObject("toolStripMenuItem4.BackgroundImage");
            toolStripMenuItem4.Image = (Image)resources.GetObject("toolStripMenuItem4.Image");
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(276, 36);
            toolStripMenuItem4.Text = "Add Customer";
            toolStripMenuItem4.Click += toolStripMenuItem4_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("exitToolStripMenuItem.BackgroundImage");
            exitToolStripMenuItem.Image = (Image)resources.GetObject("exitToolStripMenuItem.Image");
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(276, 36);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salesToolStripMenuItem, purchaseToolStripMenuItem, viewSalesHistoryToolStripMenuItem, viewPurchaseHistoryToolStripMenuItem });
            toolsToolStripMenuItem.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic);
            toolsToolStripMenuItem.Image = (Image)resources.GetObject("toolsToolStripMenuItem.Image");
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(104, 35);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // salesToolStripMenuItem
            // 
            salesToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("salesToolStripMenuItem.BackgroundImage");
            salesToolStripMenuItem.Image = (Image)resources.GetObject("salesToolStripMenuItem.Image");
            salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            salesToolStripMenuItem.Size = new Size(335, 36);
            salesToolStripMenuItem.Text = "Sales";
            salesToolStripMenuItem.Click += salesToolStripMenuItem_Click;
            // 
            // purchaseToolStripMenuItem
            // 
            purchaseToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("purchaseToolStripMenuItem.BackgroundImage");
            purchaseToolStripMenuItem.Image = (Image)resources.GetObject("purchaseToolStripMenuItem.Image");
            purchaseToolStripMenuItem.Name = "purchaseToolStripMenuItem";
            purchaseToolStripMenuItem.Size = new Size(335, 36);
            purchaseToolStripMenuItem.Text = "Purchase";
            purchaseToolStripMenuItem.Click += purchaseToolStripMenuItem_Click;
            // 
            // viewSalesHistoryToolStripMenuItem
            // 
            viewSalesHistoryToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("viewSalesHistoryToolStripMenuItem.BackgroundImage");
            viewSalesHistoryToolStripMenuItem.Image = (Image)resources.GetObject("viewSalesHistoryToolStripMenuItem.Image");
            viewSalesHistoryToolStripMenuItem.Name = "viewSalesHistoryToolStripMenuItem";
            viewSalesHistoryToolStripMenuItem.Size = new Size(335, 36);
            viewSalesHistoryToolStripMenuItem.Text = "View Sales History";
            viewSalesHistoryToolStripMenuItem.Click += viewSalesHistoryToolStripMenuItem_Click;
            // 
            // viewPurchaseHistoryToolStripMenuItem
            // 
            viewPurchaseHistoryToolStripMenuItem.BackgroundImage = (Image)resources.GetObject("viewPurchaseHistoryToolStripMenuItem.BackgroundImage");
            viewPurchaseHistoryToolStripMenuItem.Image = (Image)resources.GetObject("viewPurchaseHistoryToolStripMenuItem.Image");
            viewPurchaseHistoryToolStripMenuItem.Name = "viewPurchaseHistoryToolStripMenuItem";
            viewPurchaseHistoryToolStripMenuItem.Size = new Size(335, 36);
            viewPurchaseHistoryToolStripMenuItem.Text = "View Purchase History";
            viewPurchaseHistoryToolStripMenuItem.Click += viewPurchaseHistoryToolStripMenuItem_Click;
            // 
            // searchToolStripMenuItem
            // 
            searchToolStripMenuItem.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic);
            searchToolStripMenuItem.Image = (Image)resources.GetObject("searchToolStripMenuItem.Image");
            searchToolStripMenuItem.ImageTransparentColor = Color.Transparent;
            searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            searchToolStripMenuItem.Size = new Size(216, 35);
            searchToolStripMenuItem.Text = "Search Medicine";
            searchToolStripMenuItem.Click += searchToolStripMenuItem_Click;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic);
            guna2HtmlLabel1.ForeColor = SystemColors.ActiveCaptionText;
            guna2HtmlLabel1.Location = new Point(547, 47);
            guna2HtmlLabel1.Margin = new Padding(5, 6, 5, 6);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(670, 33);
            guna2HtmlLabel1.TabIndex = 1;
            guna2HtmlLabel1.Text = "Welcome to PharmaStock Pro – Smart Warehouse, Smart Supply";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(712, 83);
            label1.Name = "label1";
            label1.Size = new Size(110, 31);
            label1.TabIndex = 2;
            label1.Text = "Welcome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(828, 86);
            label2.Name = "label2";
            label2.Size = new Size(24, 31);
            label2.TabIndex = 3;
            label2.Text = "*";
            // 
            // main_screen
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1755, 778);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(guna2HtmlLabel1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(5, 6, 5, 6);
            Name = "main_screen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += main_screen_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem addMedicinceToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem searchToolStripMenuItem;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem dashboardToolStripMenuItem;
        private ToolStripMenuItem addUserToolStripMenuItem1;
        private ToolStripMenuItem viToolStripMenuItem;
        private ToolStripMenuItem profileToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private Label label1;
        private Label label2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem purchaseToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem viewSalesHistoryToolStripMenuItem;
        private ToolStripMenuItem viewPurchaseHistoryToolStripMenuItem;
    }
}
