namespace Biblioteca_GUI
{
    partial class FormGestionLibros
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
            lblIsbn = new Label();
            txtIsbn = new TextBox();
            lblTituloLibro = new Label();
            txtTitulo = new TextBox();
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
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            dgvLibros = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 78, 152);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(850, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar Nuevo Libro";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Font = new Font("Segoe UI", 10F);
            lblIsbn.Location = new Point(20, 60);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(41, 19);
            lblIsbn.TabIndex = 19;
            lblIsbn.Text = "ISBN:";
            // 
            // txtIsbn
            // 
            txtIsbn.Font = new Font("Segoe UI", 10F);
            txtIsbn.Location = new Point(130, 57);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(250, 25);
            txtIsbn.TabIndex = 18;
            // 
            // lblTituloLibro
            // 
            lblTituloLibro.AutoSize = true;
            lblTituloLibro.Font = new Font("Segoe UI", 10F);
            lblTituloLibro.Location = new Point(20, 95);
            lblTituloLibro.Name = "lblTituloLibro";
            lblTituloLibro.Size = new Size(46, 19);
            lblTituloLibro.TabIndex = 17;
            lblTituloLibro.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.Location = new Point(130, 92);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(250, 25);
            txtTitulo.TabIndex = 16;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Font = new Font("Segoe UI", 10F);
            lblAutor.Location = new Point(20, 130);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(47, 19);
            lblAutor.TabIndex = 15;
            lblAutor.Text = "Autor:";
            // 
            // txtAutor
            // 
            txtAutor.Font = new Font("Segoe UI", 10F);
            txtAutor.Location = new Point(130, 127);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(250, 25);
            txtAutor.TabIndex = 14;
            // 
            // lblEditorial
            // 
            lblEditorial.AutoSize = true;
            lblEditorial.Font = new Font("Segoe UI", 10F);
            lblEditorial.Location = new Point(20, 165);
            lblEditorial.Name = "lblEditorial";
            lblEditorial.Size = new Size(61, 19);
            lblEditorial.TabIndex = 13;
            lblEditorial.Text = "Editorial:";
            // 
            // txtEditorial
            // 
            txtEditorial.Font = new Font("Segoe UI", 10F);
            txtEditorial.Location = new Point(130, 162);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(250, 25);
            txtEditorial.TabIndex = 12;
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Segoe UI", 10F);
            lblAnio.Location = new Point(420, 60);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(109, 19);
            lblAnio.TabIndex = 11;
            lblAnio.Text = "Año Publicación:";
            // 
            // nudAnio
            // 
            nudAnio.Font = new Font("Segoe UI", 10F);
            nudAnio.Location = new Point(560, 57);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 1500, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(100, 25);
            nudAnio.TabIndex = 10;
            nudAnio.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 10F);
            lblCategoria.Location = new Point(420, 95);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(71, 19);
            lblCategoria.TabIndex = 9;
            lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 10F);
            cmbCategoria.Items.AddRange(new object[] { "Ficción", "No Ficción", "Ciencia", "Historia", "Tecnología", "Arte", "Infantil", "Educación", "Biografía", "Otro" });
            cmbCategoria.Location = new Point(560, 92);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(200, 25);
            cmbCategoria.TabIndex = 8;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 10F);
            lblCantidad.Location = new Point(420, 130);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(112, 19);
            lblCantidad.TabIndex = 7;
            lblCantidad.Text = "Cant. Disponible:";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(560, 127);
            nudCantidad.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 25);
            nudCantidad.TabIndex = 6;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(420, 165);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(53, 19);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 10F);
            cmbEstado.Items.AddRange(new object[] { "Disponible", "Prestado", "En Reparación" });
            cmbEstado.Location = new Point(560, 162);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(200, 25);
            cmbEstado.TabIndex = 4;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(76, 175, 80);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(130, 205);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(150, 40);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "📝 Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(158, 158, 158);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(300, 205);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(130, 40);
            btnLimpiar.TabIndex = 2;
            btnLimpiar.Text = "🗑️ Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(211, 47, 47);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(560, 205);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(130, 40);
            btnCerrar.TabIndex = 1;
            btnCerrar.Text = "❌ Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // dgvLibros
            // 
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.AllowUserToDeleteRows = false;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.BackgroundColor = Color.White;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(20, 260);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.ReadOnly = true;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.Size = new Size(810, 260);
            dgvLibros.TabIndex = 0;
            // 
            // FormGestionLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(850, 535);
            Controls.Add(dgvLibros);
            Controls.Add(btnCerrar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(nudAnio);
            Controls.Add(lblAnio);
            Controls.Add(txtEditorial);
            Controls.Add(lblEditorial);
            Controls.Add(txtAutor);
            Controls.Add(lblAutor);
            Controls.Add(txtTitulo);
            Controls.Add(lblTituloLibro);
            Controls.Add(txtIsbn);
            Controls.Add(lblIsbn);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormGestionLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar Libros";
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblIsbn;
        private TextBox txtIsbn;
        private Label lblTituloLibro;
        private TextBox txtTitulo;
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
        private Button btnRegistrar;
        private Button btnLimpiar;
        private Button btnCerrar;
        private DataGridView dgvLibros;
    }
}
