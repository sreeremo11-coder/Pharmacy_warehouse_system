namespace Pharmacy_warehouse
{
    partial class view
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(view));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            DG1 = new Guna.UI2.WinForms.Guna2DataGridView();
            btsearch = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DG1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(123, 39);
            label1.Name = "label1";
            label1.Size = new Size(172, 41);
            label1.TabIndex = 0;
            label1.Text = "View Users";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(374, 124);
            label2.Name = "label2";
            label2.Size = new Size(115, 28);
            label2.TabIndex = 2;
            label2.Text = "User Name";
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.CustomizableEdges = customizableEdges1;
            guna2TextBox1.DefaultText = "";
            guna2TextBox1.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox1.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox1.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Font = new Font("Segoe UI", 9F);
            guna2TextBox1.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Location = new Point(384, 156);
            guna2TextBox1.Margin = new Padding(3, 4, 3, 4);
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PlaceholderText = "---------------Search-------------------";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox1.Size = new Size(266, 46);
            guna2TextBox1.TabIndex = 3;
            // 
            // DG1
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            DG1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DG1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DG1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DG1.DefaultCellStyle = dataGridViewCellStyle3;
            DG1.GridColor = Color.FromArgb(231, 229, 255);
            DG1.Location = new Point(0, 261);
            DG1.Name = "DG1";
            DG1.RowHeadersVisible = false;
            DG1.RowHeadersWidth = 51;
            DG1.Size = new Size(1078, 392);
            DG1.TabIndex = 4;
            DG1.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DG1.ThemeStyle.AlternatingRowsStyle.Font = null;
            DG1.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            DG1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            DG1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            DG1.ThemeStyle.BackColor = Color.White;
            DG1.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            DG1.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            DG1.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            DG1.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DG1.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            DG1.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DG1.ThemeStyle.HeaderStyle.Height = 4;
            DG1.ThemeStyle.ReadOnly = false;
            DG1.ThemeStyle.RowsStyle.BackColor = Color.White;
            DG1.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DG1.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DG1.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            DG1.ThemeStyle.RowsStyle.Height = 29;
            DG1.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            DG1.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // btsearch
            // 
            btsearch.AutoRoundedCorners = true;
            btsearch.CustomizableEdges = customizableEdges3;
            btsearch.DisabledState.BorderColor = Color.DarkGray;
            btsearch.DisabledState.CustomBorderColor = Color.DarkGray;
            btsearch.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btsearch.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btsearch.Font = new Font("Segoe UI", 9F);
            btsearch.ForeColor = Color.White;
            btsearch.Location = new Point(609, 209);
            btsearch.Name = "btsearch";
            btsearch.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btsearch.Size = new Size(228, 46);
            btsearch.TabIndex = 5;
            btsearch.Text = "Search";
            // 
            // view
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btsearch);
            Controls.Add(DG1);
            Controls.Add(guna2TextBox1);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "view";
            Size = new Size(1084, 665);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)DG1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2DataGridView DG1;
        private Guna.UI2.WinForms.Guna2Button btsearch;
    }
}
