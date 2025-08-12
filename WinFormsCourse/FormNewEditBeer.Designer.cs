namespace WinFormsCourse
{
    partial class FormNewEditBeer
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtName = new TextBox();
            cboBrand = new ComboBox();
            txtAlcohol = new TextBox();
            btnGuardar = new Button();
            txtDescripcion = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtPrecio = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)txtPrecio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 35);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 101);
            label2.Name = "label2";
            label2.Size = new Size(64, 25);
            label2.TabIndex = 1;
            label2.Text = "Marca:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 167);
            label3.Name = "label3";
            label3.Size = new Size(76, 25);
            label3.TabIndex = 2;
            label3.Text = "Alcohol:";
            // 
            // txtName
            // 
            txtName.Location = new Point(158, 42);
            txtName.MaxLength = 50;
            txtName.Name = "txtName";
            txtName.Size = new Size(322, 31);
            txtName.TabIndex = 1;
            // 
            // cboBrand
            // 
            cboBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBrand.FormattingEnabled = true;
            cboBrand.Location = new Point(158, 101);
            cboBrand.Name = "cboBrand";
            cboBrand.Size = new Size(322, 33);
            cboBrand.TabIndex = 2;
            // 
            // txtAlcohol
            // 
            txtAlcohol.Location = new Point(158, 167);
            txtAlcohol.Name = "txtAlcohol";
            txtAlcohol.Size = new Size(322, 31);
            txtAlcohol.TabIndex = 3;
            txtAlcohol.KeyPress += txtAlcohol_KeyPress;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(158, 349);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(180, 70);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(155, 233);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(322, 31);
            txtDescripcion.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 233);
            label4.Name = "label4";
            label4.Size = new Size(108, 25);
            label4.TabIndex = 5;
            label4.Text = "Descripción:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 295);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 6;
            label5.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(158, 289);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(180, 31);
            txtPrecio.TabIndex = 5;
            // 
            // FormNewEditBeer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 422);
            Controls.Add(txtPrecio);
            Controls.Add(label5);
            Controls.Add(txtDescripcion);
            Controls.Add(label4);
            Controls.Add(btnGuardar);
            Controls.Add(txtAlcohol);
            Controls.Add(cboBrand);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNewEditBeer";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Cerveza";
            Load += FormNewEditBeer_Load;
            ((System.ComponentModel.ISupportInitialize)txtPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtName;
        private ComboBox cboBrand;
        private TextBox txtAlcohol;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label label4;
        private Label label5;
        private NumericUpDown txtPrecio;
    }
}