namespace Pharmacy_warehouse
{
    partial class view_purchase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(view_purchase));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btsearch = new Guna.UI2.WinForms.Guna2Button();
            txtsearch = new Guna.UI2.WinForms.Guna2TextBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            DG1 = new DataGridView();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            guna2GradientButton3 = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DG1).BeginInit();
            SuspendLayout();
            // 
            // btsearch
            // 
            btsearch.AutoRoundedCorners = true;
            btsearch.BackColor = Color.Transparent;
            btsearch.CustomizableEdges = customizableEdges1;
            btsearch.DisabledState.BorderColor = Color.DarkGray;
            btsearch.DisabledState.CustomBorderColor = Color.DarkGray;
            btsearch.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btsearch.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btsearch.Font = new Font("Segoe UI", 9F);
            btsearch.ForeColor = Color.White;
            btsearch.Location = new Point(602, 197);
            btsearch.Name = "btsearch";
            btsearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btsearch.Size = new Size(228, 46);
            btsearch.TabIndex = 23;
            btsearch.Text = "Search";
            btsearch.Click += btsearch_Click;
            // 
            // txtsearch
            // 
            txtsearch.AutoRoundedCorners = true;
            txtsearch.BackColor = Color.Transparent;
            txtsearch.CustomizableEdges = customizableEdges3;
            txtsearch.DefaultText = "";
            txtsearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtsearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtsearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtsearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtsearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtsearch.Font = new Font("Segoe UI", 9F);
            txtsearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtsearch.Location = new Point(377, 144);
            txtsearch.Margin = new Padding(3, 4, 3, 4);
            txtsearch.Name = "txtsearch";
            txtsearch.PlaceholderText = "---------------Search-------------------";
            txtsearch.SelectedText = "";
            txtsearch.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtsearch.Size = new Size(266, 46);
            txtsearch.TabIndex = 21;
            txtsearch.TextChanged += txtsearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(367, 112);
            label2.Name = "label2";
            label2.Size = new Size(176, 28);
            label2.TabIndex = 20;
            label2.Text = "Enter Medicine ID";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(116, 27);
            label1.Name = "label1";
            label1.Size = new Size(334, 41);
            label1.TabIndex = 18;
            label1.Text = "View Purchase History";
            // 
            // DG1
            // 
            DG1.BackgroundColor = SystemColors.ButtonHighlight;
            DG1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DG1.Location = new Point(3, 249);
            DG1.Name = "DG1";
            DG1.RowHeadersWidth = 51;
            DG1.Size = new Size(1071, 392);
            DG1.TabIndex = 24;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // guna2GradientButton3
            // 
            guna2GradientButton3.AutoRoundedCorners = true;
            guna2GradientButton3.BackColor = Color.Transparent;
            guna2GradientButton3.CustomizableEdges = customizableEdges5;
            guna2GradientButton3.DisabledState.BorderColor = Color.DarkGray;
            guna2GradientButton3.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2GradientButton3.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2GradientButton3.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            guna2GradientButton3.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2GradientButton3.FillColor = Color.RosyBrown;
            guna2GradientButton3.FillColor2 = Color.FromArgb(181, 228, 207);
            guna2GradientButton3.Font = new Font("Segoe UI", 9F);
            guna2GradientButton3.ForeColor = Color.Black;
            guna2GradientButton3.Location = new Point(836, 197);
            guna2GradientButton3.Name = "guna2GradientButton3";
            guna2GradientButton3.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2GradientButton3.Size = new Size(216, 46);
            guna2GradientButton3.TabIndex = 25;
            guna2GradientButton3.Text = "Print";
            guna2GradientButton3.Click += guna2GradientButton3_Click;
            // 
            // view_purchase
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1075, 649);
            Controls.Add(guna2GradientButton3);
            Controls.Add(DG1);
            Controls.Add(btsearch);
            Controls.Add(txtsearch);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "view_purchase";
            Text = "view_purchase";
            Load += view_purchase_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)DG1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btsearch;
        private Guna.UI2.WinForms.Guna2TextBox txtsearch;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView DG1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private Guna.UI2.WinForms.Guna2GradientButton guna2GradientButton3;
    }
}