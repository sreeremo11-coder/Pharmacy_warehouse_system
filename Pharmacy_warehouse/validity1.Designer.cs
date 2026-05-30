namespace Pharmacy_warehouse
{
    partial class validity1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(validity1));
            label3 = new Label();
            guna2GradientButton1 = new Guna.UI2.WinForms.Guna2GradientButton();
            txtsearch = new Guna.UI2.WinForms.Guna2TextBox();
            label2 = new Label();
            label1 = new Label();
            DG1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DG1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(54, 228);
            label3.Name = "label3";
            label3.Size = new Size(178, 31);
            label3.TabIndex = 15;
            label3.Text = "Valid Medicines";
            // 
            // guna2GradientButton1
            // 
            guna2GradientButton1.AutoRoundedCorners = true;
            guna2GradientButton1.BackColor = Color.Transparent;
            guna2GradientButton1.CustomizableEdges = customizableEdges1;
            guna2GradientButton1.DisabledState.BorderColor = Color.DarkGray;
            guna2GradientButton1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2GradientButton1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2GradientButton1.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            guna2GradientButton1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2GradientButton1.FillColor = Color.FromArgb(181, 228, 207);
            guna2GradientButton1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            guna2GradientButton1.ForeColor = Color.White;
            guna2GradientButton1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            guna2GradientButton1.Location = new Point(636, 149);
            guna2GradientButton1.Name = "guna2GradientButton1";
            guna2GradientButton1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2GradientButton1.Size = new Size(211, 47);
            guna2GradientButton1.TabIndex = 14;
            guna2GradientButton1.Text = "Check";
            guna2GradientButton1.Click += guna2GradientButton1_Click;
            // 
            // txtsearch
            // 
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
            txtsearch.Location = new Point(293, 101);
            txtsearch.Margin = new Padding(3, 4, 3, 4);
            txtsearch.Name = "txtsearch";
            txtsearch.PlaceholderText = "-------------------------Search-----------------------------";
            txtsearch.SelectedText = "";
            txtsearch.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtsearch.Size = new Size(380, 41);
            txtsearch.TabIndex = 13;
            txtsearch.TextChanged += txtsearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(267, 66);
            label2.Name = "label2";
            label2.Size = new Size(76, 31);
            label2.TabIndex = 12;
            label2.Text = "Check";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 6);
            label1.Name = "label1";
            label1.Size = new Size(404, 46);
            label1.TabIndex = 11;
            label1.Text = "Medicine Validity Check";
            // 
            // DG1
            // 
            DG1.BackgroundColor = SystemColors.ButtonHighlight;
            DG1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DG1.Location = new Point(12, 262);
            DG1.Name = "DG1";
            DG1.RowHeadersWidth = 51;
            DG1.Size = new Size(989, 397);
            DG1.TabIndex = 16;
            DG1.CellContentClick += DG1_CellContentClick;
            // 
            // validity1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1070, 680);
            Controls.Add(DG1);
            Controls.Add(label3);
            Controls.Add(guna2GradientButton1);
            Controls.Add(txtsearch);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "validity1";
            Text = "validity1";
            Load += validity1_Load;
            ((System.ComponentModel.ISupportInitialize)DG1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Guna.UI2.WinForms.Guna2GradientButton guna2GradientButton1;
        private Guna.UI2.WinForms.Guna2TextBox txtsearch;
        private Label label2;
        private Label label1;
        private DataGridView DG1;
    }
}