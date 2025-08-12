namespace WinFormsCourse
{
    partial class FormNewSale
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            CboBeer = new ComboBox();
            label2 = new Label();
            txtQuantity = new NumericUpDown();
            btnAgregar = new Button();
            dtgBeer = new DataGridView();
            IdBeer = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            BeerName = new DataGridViewTextBoxColumn();
            UnitePrice = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnGenerarVenta = new Button();
            label3 = new Label();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)txtQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgBeer).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 39);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 0;
            label1.Text = "Cerveza:";
            // 
            // CboBeer
            // 
            CboBeer.DropDownStyle = ComboBoxStyle.DropDownList;
            CboBeer.FormattingEnabled = true;
            CboBeer.Location = new Point(106, 33);
            CboBeer.Name = "CboBeer";
            CboBeer.Size = new Size(213, 33);
            CboBeer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(366, 39);
            label2.Name = "label2";
            label2.Size = new Size(87, 25);
            label2.TabIndex = 2;
            label2.Text = "Cantidad:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(460, 35);
            txtQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(180, 31);
            txtQuantity.TabIndex = 2;
            txtQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(705, 25);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(178, 53);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dtgBeer
            // 
            dtgBeer.AllowUserToAddRows = false;
            dtgBeer.AllowUserToDeleteRows = false;
            dtgBeer.AllowUserToResizeRows = false;
            dtgBeer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgBeer.Columns.AddRange(new DataGridViewColumn[] { IdBeer, Quantity, BeerName, UnitePrice, Total });
            dtgBeer.Location = new Point(23, 94);
            dtgBeer.MultiSelect = false;
            dtgBeer.Name = "dtgBeer";
            dtgBeer.ReadOnly = true;
            dtgBeer.RowHeadersVisible = false;
            dtgBeer.RowHeadersWidth = 62;
            dtgBeer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgBeer.Size = new Size(860, 483);
            dtgBeer.TabIndex = 4;
            // 
            // IdBeer
            // 
            IdBeer.HeaderText = "IdBeer";
            IdBeer.MinimumWidth = 8;
            IdBeer.Name = "IdBeer";
            IdBeer.ReadOnly = true;
            IdBeer.Visible = false;
            IdBeer.Width = 150;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Cantidad";
            Quantity.MinimumWidth = 8;
            Quantity.Name = "Quantity";
            Quantity.ReadOnly = true;
            Quantity.Width = 150;
            // 
            // BeerName
            // 
            BeerName.HeaderText = "Nombre";
            BeerName.MinimumWidth = 8;
            BeerName.Name = "BeerName";
            BeerName.ReadOnly = true;
            BeerName.Width = 150;
            // 
            // UnitePrice
            // 
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = "0";
            UnitePrice.DefaultCellStyle = dataGridViewCellStyle1;
            UnitePrice.HeaderText = "Precio Unitario";
            UnitePrice.MinimumWidth = 8;
            UnitePrice.Name = "UnitePrice";
            UnitePrice.ReadOnly = true;
            UnitePrice.Width = 150;
            // 
            // Total
            // 
            dataGridViewCellStyle2.Format = "C2";
            dataGridViewCellStyle2.NullValue = "0";
            Total.DefaultCellStyle = dataGridViewCellStyle2;
            Total.HeaderText = "Total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.ReadOnly = true;
            Total.Width = 150;
            // 
            // btnGenerarVenta
            // 
            btnGenerarVenta.Location = new Point(647, 607);
            btnGenerarVenta.Name = "btnGenerarVenta";
            btnGenerarVenta.Size = new Size(236, 53);
            btnGenerarVenta.TabIndex = 5;
            btnGenerarVenta.Text = "Generar Venta";
            btnGenerarVenta.UseVisualStyleBackColor = true;
            btnGenerarVenta.Click += btnGenerarVenta_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 607);
            label3.Name = "label3";
            label3.Size = new Size(70, 32);
            label3.TabIndex = 6;
            label3.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(106, 607);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(87, 32);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "S/ 0.00";
            // 
            // FormNewSale
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(911, 694);
            Controls.Add(lblTotal);
            Controls.Add(label3);
            Controls.Add(btnGenerarVenta);
            Controls.Add(dtgBeer);
            Controls.Add(btnAgregar);
            Controls.Add(txtQuantity);
            Controls.Add(label2);
            Controls.Add(CboBeer);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNewSale";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Venta";
            Load += FormNewSale_Load;
            ((System.ComponentModel.ISupportInitialize)txtQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgBeer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox CboBeer;
        private Label label2;
        private NumericUpDown txtQuantity;
        private Button btnAgregar;
        private DataGridView dtgBeer;
        private Button btnGenerarVenta;
        private DataGridViewTextBoxColumn IdBeer;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn BeerName;
        private DataGridViewTextBoxColumn UnitePrice;
        private DataGridViewTextBoxColumn Total;
        private Label label3;
        private Label lblTotal;
    }
}