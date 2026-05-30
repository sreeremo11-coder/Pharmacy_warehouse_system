namespace Pharmacy_warehouse
{
    partial class View_medicine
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(View_medicine));
            label1 = new Label();
            label2 = new Label();
            guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            Viewmed = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2GradientButton1 = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)Viewmed).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 10);
            label1.Name = "label1";
            label1.Size = new Size(252, 46);
            label1.TabIndex = 0;
            label1.Text = "View Medicine";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(249, 124);
            label2.Name = "label2";
            label2.Size = new Size(176, 31);
            label2.TabIndex = 1;
            label2.Text = "Medicine Name";
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.BackColor = Color.Transparent;
            guna2TextBox1.CustomizableEdges = customizableEdges1;
            guna2TextBox1.DefaultText = "";
            guna2TextBox1.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox1.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox1.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Font = new Font("Segoe UI", 9F);
            guna2TextBox1.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Location = new Point(306, 159);
            guna2TextBox1.Margin = new Padding(3, 4, 3, 4);
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PlaceholderText = "-------------------------Search-----------------------------";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox1.Size = new Size(380, 41);
            guna2TextBox1.TabIndex = 2;
            // 
            // Viewmed
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            Viewmed.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            Viewmed.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            Viewmed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            Viewmed.DefaultCellStyle = dataGridViewCellStyle3;
            Viewmed.GridColor = Color.FromArgb(231, 229, 255);
            Viewmed.Location = new Point(3, 285);
            Viewmed.Name = "Viewmed";
            Viewmed.RowHeadersVisible = false;
            Viewmed.RowHeadersWidth = 51;
            Viewmed.Size = new Size(917, 325);
            Viewmed.TabIndex = 3;
            Viewmed.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            Viewmed.ThemeStyle.AlternatingRowsStyle.Font = null;
            Viewmed.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            Viewmed.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            Viewmed.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            Viewmed.ThemeStyle.BackColor = Color.White;
            Viewmed.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            Viewmed.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            Viewmed.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            Viewmed.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            Viewmed.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            Viewmed.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Viewmed.ThemeStyle.HeaderStyle.Height = 4;
            Viewmed.ThemeStyle.ReadOnly = false;
            Viewmed.ThemeStyle.RowsStyle.BackColor = Color.White;
            Viewmed.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            Viewmed.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            Viewmed.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            Viewmed.ThemeStyle.RowsStyle.Height = 29;
            Viewmed.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            Viewmed.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // guna2GradientButton1
            // 
            guna2GradientButton1.AutoRoundedCorners = true;
            guna2GradientButton1.BackColor = Color.Transparent;
            guna2GradientButton1.CustomizableEdges = customizableEdges3;
            guna2GradientButton1.DisabledState.BorderColor = Color.DarkGray;
            guna2GradientButton1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2GradientButton1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2GradientButton1.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            guna2GradientButton1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2GradientButton1.FillColor = Color.FromArgb(181, 228, 207);
            guna2GradientButton1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            guna2GradientButton1.ForeColor = Color.White;
            guna2GradientButton1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            guna2GradientButton1.Location = new Point(560, 216);
            guna2GradientButton1.Name = "guna2GradientButton1";
            guna2GradientButton1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2GradientButton1.Size = new Size(211, 47);
            guna2GradientButton1.TabIndex = 4;
            guna2GradientButton1.Text = "Search";
            // 
            // View_medicine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(guna2GradientButton1);
            Controls.Add(Viewmed);
            Controls.Add(guna2TextBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "View_medicine";
            Size = new Size(923, 613);
            ((System.ComponentModel.ISupportInitialize)Viewmed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2DataGridView Viewmed;
        private Guna.UI2.WinForms.Guna2GradientButton guna2GradientButton1;
    }
}
