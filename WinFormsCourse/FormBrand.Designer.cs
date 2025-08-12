namespace WinFormsCourse
{
    partial class FormBrand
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
            panel1 = new Panel();
            btnNuevaMarca = new Button();
            dtgBrand = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgBrand).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNuevaMarca);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 150);
            panel1.TabIndex = 0;
            // 
            // btnNuevaMarca
            // 
            btnNuevaMarca.Location = new Point(12, 63);
            btnNuevaMarca.Name = "btnNuevaMarca";
            btnNuevaMarca.Size = new Size(222, 64);
            btnNuevaMarca.TabIndex = 0;
            btnNuevaMarca.Text = "Nueva Marca";
            btnNuevaMarca.UseVisualStyleBackColor = true;
            btnNuevaMarca.Click += btnNuevaMarca_Click;
            // 
            // dtgBrand
            // 
            dtgBrand.AllowUserToAddRows = false;
            dtgBrand.AllowUserToDeleteRows = false;
            dtgBrand.AllowUserToResizeRows = false;
            dtgBrand.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgBrand.Dock = DockStyle.Fill;
            dtgBrand.Location = new Point(0, 150);
            dtgBrand.MultiSelect = false;
            dtgBrand.Name = "dtgBrand";
            dtgBrand.ReadOnly = true;
            dtgBrand.RowHeadersVisible = false;
            dtgBrand.RowHeadersWidth = 62;
            dtgBrand.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgBrand.Size = new Size(800, 300);
            dtgBrand.TabIndex = 1;
            dtgBrand.CellContentClick += dtgBrand_CellContentClick;
            // 
            // FormBrand
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtgBrand);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBrand";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Marcas";
            Load += FormBrand_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgBrand).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dtgBrand;
        private Button btnNuevaMarca;
    }
}