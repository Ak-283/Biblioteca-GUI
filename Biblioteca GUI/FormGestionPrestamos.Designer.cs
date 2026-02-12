namespace Biblioteca_GUI
{
    partial class FormGestionPrestamos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            grpNuevoPrestamo = new GroupBox();
            lblIsbn = new Label();
            cmbLibros = new ComboBox();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblFechaPrestamo = new Label();
            dtpFechaPrestamo = new DateTimePicker();
            lblFechaDevolucion = new Label();
            txtFechaDevolucion = new TextBox();
            btnRegistrarPrestamo = new Button();
            lblPrestamosActivos = new Label();
            dgvPrestamos = new DataGridView();
            btnDevolver = new Button();
            btnCerrar = new Button();
            grpNuevoPrestamo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(156, 39, 176);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(850, 45);
            lblTitulo.TabIndex = 5;
            lblTitulo.Text = "Gestión de Préstamos";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpNuevoPrestamo
            // 
            grpNuevoPrestamo.Controls.Add(lblIsbn);
            grpNuevoPrestamo.Controls.Add(cmbLibros);
            grpNuevoPrestamo.Controls.Add(lblUsuario);
            grpNuevoPrestamo.Controls.Add(txtUsuario);
            grpNuevoPrestamo.Controls.Add(lblFechaPrestamo);
            grpNuevoPrestamo.Controls.Add(dtpFechaPrestamo);
            grpNuevoPrestamo.Controls.Add(lblFechaDevolucion);
            grpNuevoPrestamo.Controls.Add(txtFechaDevolucion);
            grpNuevoPrestamo.Controls.Add(btnRegistrarPrestamo);
            grpNuevoPrestamo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpNuevoPrestamo.Location = new Point(20, 55);
            grpNuevoPrestamo.Name = "grpNuevoPrestamo";
            grpNuevoPrestamo.Size = new Size(810, 150);
            grpNuevoPrestamo.TabIndex = 4;
            grpNuevoPrestamo.TabStop = false;
            grpNuevoPrestamo.Text = "Nuevo Préstamo";
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Font = new Font("Segoe UI", 9F);
            lblIsbn.Location = new Point(15, 33);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(37, 15);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "Libro:";
            // 
            // cmbLibros
            // 
            cmbLibros.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLibros.Font = new Font("Segoe UI", 9F);
            cmbLibros.Location = new Point(130, 30);
            cmbLibros.Name = "cmbLibros";
            cmbLibros.Size = new Size(350, 23);
            cmbLibros.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F);
            lblUsuario.Location = new Point(15, 68);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(97, 15);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Nombre Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 9F);
            txtUsuario.Location = new Point(130, 65);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(350, 23);
            txtUsuario.TabIndex = 3;
            // 
            // lblFechaPrestamo
            // 
            lblFechaPrestamo.AutoSize = true;
            lblFechaPrestamo.Font = new Font("Segoe UI", 9F);
            lblFechaPrestamo.Location = new Point(510, 33);
            lblFechaPrestamo.Name = "lblFechaPrestamo";
            lblFechaPrestamo.Size = new Size(94, 15);
            lblFechaPrestamo.TabIndex = 4;
            lblFechaPrestamo.Text = "Fecha Préstamo:";
            // 
            // dtpFechaPrestamo
            // 
            dtpFechaPrestamo.Font = new Font("Segoe UI", 9F);
            dtpFechaPrestamo.Format = DateTimePickerFormat.Short;
            dtpFechaPrestamo.Location = new Point(640, 30);
            dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            dtpFechaPrestamo.Size = new Size(150, 23);
            dtpFechaPrestamo.TabIndex = 5;
            dtpFechaPrestamo.ValueChanged += DtpFechaPrestamo_ValueChanged;
            // 
            // lblFechaDevolucion
            // 
            lblFechaDevolucion.AutoSize = true;
            lblFechaDevolucion.Font = new Font("Segoe UI", 9F);
            lblFechaDevolucion.Location = new Point(510, 68);
            lblFechaDevolucion.Name = "lblFechaDevolucion";
            lblFechaDevolucion.Size = new Size(120, 15);
            lblFechaDevolucion.TabIndex = 6;
            lblFechaDevolucion.Text = "Devolución Esperada:";
            // 
            // txtFechaDevolucion
            // 
            txtFechaDevolucion.BackColor = Color.FromArgb(240, 240, 240);
            txtFechaDevolucion.Font = new Font("Segoe UI", 9F);
            txtFechaDevolucion.Location = new Point(640, 65);
            txtFechaDevolucion.Name = "txtFechaDevolucion";
            txtFechaDevolucion.ReadOnly = true;
            txtFechaDevolucion.Size = new Size(150, 23);
            txtFechaDevolucion.TabIndex = 7;
            // 
            // btnRegistrarPrestamo
            // 
            btnRegistrarPrestamo.BackColor = Color.FromArgb(156, 39, 176);
            btnRegistrarPrestamo.FlatAppearance.BorderSize = 0;
            btnRegistrarPrestamo.FlatStyle = FlatStyle.Flat;
            btnRegistrarPrestamo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarPrestamo.ForeColor = Color.White;
            btnRegistrarPrestamo.Location = new Point(130, 100);
            btnRegistrarPrestamo.Name = "btnRegistrarPrestamo";
            btnRegistrarPrestamo.Size = new Size(200, 38);
            btnRegistrarPrestamo.TabIndex = 8;
            btnRegistrarPrestamo.Text = "📝 Registrar Préstamo";
            btnRegistrarPrestamo.UseVisualStyleBackColor = false;
            btnRegistrarPrestamo.Click += BtnRegistrarPrestamo_Click;
            // 
            // lblPrestamosActivos
            // 
            lblPrestamosActivos.AutoSize = true;
            lblPrestamosActivos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrestamosActivos.ForeColor = Color.FromArgb(0, 78, 152);
            lblPrestamosActivos.Location = new Point(20, 215);
            lblPrestamosActivos.Name = "lblPrestamosActivos";
            lblPrestamosActivos.Size = new Size(217, 20);
            lblPrestamosActivos.TabIndex = 3;
            lblPrestamosActivos.Text = "Préstamos Activos y Vencidos";
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.AllowUserToDeleteRows = false;
            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.BackgroundColor = Color.White;
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(20, 240);
            dgvPrestamos.MultiSelect = false;
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.ReadOnly = true;
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.Size = new Size(810, 220);
            dgvPrestamos.TabIndex = 2;
            // 
            // btnDevolver
            // 
            btnDevolver.BackColor = Color.FromArgb(76, 175, 80);
            btnDevolver.FlatAppearance.BorderSize = 0;
            btnDevolver.FlatStyle = FlatStyle.Flat;
            btnDevolver.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDevolver.ForeColor = Color.White;
            btnDevolver.Location = new Point(20, 470);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(200, 40);
            btnDevolver.TabIndex = 1;
            btnDevolver.Text = "🔙 Registrar Devolución";
            btnDevolver.UseVisualStyleBackColor = false;
            btnDevolver.Click += BtnDevolver_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(158, 158, 158);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(710, 470);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 40);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "❌ Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FormGestionPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(850, 525);
            Controls.Add(btnCerrar);
            Controls.Add(btnDevolver);
            Controls.Add(dgvPrestamos);
            Controls.Add(lblPrestamosActivos);
            Controls.Add(grpNuevoPrestamo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormGestionPrestamos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Préstamos";
            grpNuevoPrestamo.ResumeLayout(false);
            grpNuevoPrestamo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private GroupBox grpNuevoPrestamo;
        private Label lblIsbn;
        private ComboBox cmbLibros;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblFechaPrestamo;
        private DateTimePicker dtpFechaPrestamo;
        private Label lblFechaDevolucion;
        private TextBox txtFechaDevolucion;
        private Button btnRegistrarPrestamo;
        private Label lblPrestamosActivos;
        private DataGridView dgvPrestamos;
        private Button btnDevolver;
        private Button btnCerrar;
    }
}
