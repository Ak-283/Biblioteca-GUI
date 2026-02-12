namespace Biblioteca_GUI
{
    partial class FormEdicionLibros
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
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dgvLibros = new DataGridView();
            grpEdicion = new GroupBox();
            lblIsbn = new Label();
            txtIsbn = new TextBox();
            lblTituloLibro = new Label();
            txtTituloLibro = new TextBox();
            lblAutor = new Label();
            txtAutor = new TextBox();
            lblEditorial = new Label();
            txtEditorial = new TextBox();
            lblAnio = new Label();
            nudAnio = new NumericUpDown();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            grpEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 150, 136);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(880, 45);
            lblTitulo.TabIndex = 6;
            lblTitulo.Text = "Editar / Eliminar Libros";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.Location = new Point(20, 55);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(172, 19);
            lblBuscar.TabIndex = 5;
            lblBuscar.Text = "Buscar (Título/Autor/ISBN):";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(200, 52);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(300, 25);
            txtBuscar.TabIndex = 4;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(0, 120, 215);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 10F);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(520, 50);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 30);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += BtnBuscar_Click;
            // 
            // dgvLibros
            // 
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.AllowUserToDeleteRows = false;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.BackgroundColor = Color.White;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(20, 90);
            dgvLibros.MultiSelect = false;
            dgvLibros.Name = "dgvLibros";
            dgvLibros.ReadOnly = true;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.Size = new Size(840, 200);
            dgvLibros.TabIndex = 2;
            dgvLibros.CellClick += DgvLibros_CellClick;
            // 
            // grpEdicion
            // 
            grpEdicion.Controls.Add(lblIsbn);
            grpEdicion.Controls.Add(txtIsbn);
            grpEdicion.Controls.Add(lblTituloLibro);
            grpEdicion.Controls.Add(txtTituloLibro);
            grpEdicion.Controls.Add(lblAutor);
            grpEdicion.Controls.Add(txtAutor);
            grpEdicion.Controls.Add(lblEditorial);
            grpEdicion.Controls.Add(txtEditorial);
            grpEdicion.Controls.Add(lblAnio);
            grpEdicion.Controls.Add(nudAnio);
            grpEdicion.Controls.Add(lblCategoria);
            grpEdicion.Controls.Add(cmbCategoria);
            grpEdicion.Controls.Add(lblCantidad);
            grpEdicion.Controls.Add(nudCantidad);
            grpEdicion.Controls.Add(lblEstado);
            grpEdicion.Controls.Add(cmbEstado);
            grpEdicion.Controls.Add(btnActualizar);
            grpEdicion.Controls.Add(btnEliminar);
            grpEdicion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpEdicion.Location = new Point(20, 300);
            grpEdicion.Name = "grpEdicion";
            grpEdicion.Size = new Size(840, 200);
            grpEdicion.TabIndex = 1;
            grpEdicion.TabStop = false;
            grpEdicion.Text = "Editar Libro Seleccionado";
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Font = new Font("Segoe UI", 9F);
            lblIsbn.Location = new Point(15, 30);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(35, 15);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "ISBN:";
            // 
            // txtIsbn
            // 
            txtIsbn.BackColor = Color.FromArgb(240, 240, 240);
            txtIsbn.Font = new Font("Segoe UI", 9F);
            txtIsbn.Location = new Point(120, 27);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.ReadOnly = true;
            txtIsbn.Size = new Size(200, 23);
            txtIsbn.TabIndex = 1;
            // 
            // lblTituloLibro
            // 
            lblTituloLibro.AutoSize = true;
            lblTituloLibro.Font = new Font("Segoe UI", 9F);
            lblTituloLibro.Location = new Point(15, 60);
            lblTituloLibro.Name = "lblTituloLibro";
            lblTituloLibro.Size = new Size(41, 15);
            lblTituloLibro.TabIndex = 2;
            lblTituloLibro.Text = "Título:";
            // 
            // txtTituloLibro
            // 
            txtTituloLibro.Font = new Font("Segoe UI", 9F);
            txtTituloLibro.Location = new Point(120, 57);
            txtTituloLibro.Name = "txtTituloLibro";
            txtTituloLibro.Size = new Size(200, 23);
            txtTituloLibro.TabIndex = 3;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Font = new Font("Segoe UI", 9F);
            lblAutor.Location = new Point(15, 90);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(40, 15);
            lblAutor.TabIndex = 4;
            lblAutor.Text = "Autor:";
            // 
            // txtAutor
            // 
            txtAutor.Font = new Font("Segoe UI", 9F);
            txtAutor.Location = new Point(120, 87);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(200, 23);
            txtAutor.TabIndex = 5;
            // 
            // lblEditorial
            // 
            lblEditorial.AutoSize = true;
            lblEditorial.Font = new Font("Segoe UI", 9F);
            lblEditorial.Location = new Point(15, 120);
            lblEditorial.Name = "lblEditorial";
            lblEditorial.Size = new Size(53, 15);
            lblEditorial.TabIndex = 6;
            lblEditorial.Text = "Editorial:";
            // 
            // txtEditorial
            // 
            txtEditorial.Font = new Font("Segoe UI", 9F);
            txtEditorial.Location = new Point(120, 117);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(200, 23);
            txtEditorial.TabIndex = 7;
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Segoe UI", 9F);
            lblAnio.Location = new Point(350, 30);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(32, 15);
            lblAnio.TabIndex = 8;
            lblAnio.Text = "Año:";
            // 
            // nudAnio
            // 
            nudAnio.Font = new Font("Segoe UI", 9F);
            nudAnio.Location = new Point(470, 27);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 1500, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(100, 23);
            nudAnio.TabIndex = 9;
            nudAnio.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9F);
            lblCategoria.Location = new Point(350, 60);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(61, 15);
            lblCategoria.TabIndex = 10;
            lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 9F);
            cmbCategoria.Items.AddRange(new object[] { "Ficción", "No Ficción", "Ciencia", "Historia", "Tecnología", "Arte", "Infantil", "Educación", "Biografía", "Otro" });
            cmbCategoria.Location = new Point(470, 57);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(170, 23);
            cmbCategoria.TabIndex = 11;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F);
            lblCantidad.Location = new Point(350, 90);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(97, 15);
            lblCantidad.TabIndex = 12;
            lblCantidad.Text = "Cant. Disponible:";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F);
            nudCantidad.Location = new Point(470, 87);
            nudCantidad.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 23);
            nudCantidad.TabIndex = 13;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F);
            lblEstado.Location = new Point(350, 120);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 14;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 9F);
            cmbEstado.Items.AddRange(new object[] { "Disponible", "Prestado", "En Reparación" });
            cmbEstado.Location = new Point(470, 117);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(170, 23);
            cmbEstado.TabIndex = 15;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(0, 150, 136);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(670, 30);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 16;
            btnActualizar.Text = "⬆️ Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(211, 47, 47);
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(670, 80);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 40);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "X Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(158, 158, 158);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(740, 510);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 35);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "? Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FormEdicionLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 555);
            Controls.Add(btnCerrar);
            Controls.Add(grpEdicion);
            Controls.Add(dgvLibros);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormEdicionLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar / Eliminar Libros";
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            grpEdicion.ResumeLayout(false);
            grpEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private DataGridView dgvLibros;
        private GroupBox grpEdicion;
        private Label lblIsbn;
        private TextBox txtIsbn;
        private Label lblTituloLibro;
        private TextBox txtTituloLibro;
        private Label lblAutor;
        private TextBox txtAutor;
        private Label lblEditorial;
        private TextBox txtEditorial;
        private Label lblAnio;
        private NumericUpDown nudAnio;
        private Label lblCategoria;
        private ComboBox cmbCategoria;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCerrar;
    }
}
