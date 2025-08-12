namespace WinFormsCourse
{
    partial class FormBeer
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
            btnNuevaCerveza = new Button();
            dtgBeer = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgBeer).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNuevaCerveza);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 150);
            panel1.TabIndex = 1;
            // 
            // btnNuevaCerveza
            // 
            btnNuevaCerveza.Location = new Point(12, 63);
            btnNuevaCerveza.Name = "btnNuevaCerveza";
            btnNuevaCerveza.Size = new Size(222, 64);
            btnNuevaCerveza.TabIndex = 0;
            btnNuevaCerveza.Text = "Nueva Cerveza";
            btnNuevaCerveza.UseVisualStyleBackColor = true;
            btnNuevaCerveza.Click += btnNuevaCerveza_Click;
            // 
            // dtgBeer
            // 
            dtgBeer.AllowUserToAddRows = false;
            dtgBeer.AllowUserToDeleteRows = false;
            dtgBeer.AllowUserToResizeRows = false;
            dtgBeer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgBeer.Dock = DockStyle.Fill;
            dtgBeer.Location = new Point(0, 150);
            dtgBeer.MultiSelect = false;
            dtgBeer.Name = "dtgBeer";
            dtgBeer.ReadOnly = true;
            dtgBeer.RowHeadersVisible = false;
            dtgBeer.RowHeadersWidth = 62;
            dtgBeer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgBeer.Size = new Size(800, 300);
            dtgBeer.TabIndex = 2;
            dtgBeer.CellContentClick += dtgBeer_CellContentClick;
            // 
            // FormBeer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtgBeer);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBeer";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cervezas";
            Load += FormBeer_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgBeer).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnNuevaCerveza;
        private DataGridView dtgBeer;
    }
}