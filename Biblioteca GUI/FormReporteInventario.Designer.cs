namespace Biblioteca_GUI
{
    partial class FormReporteInventario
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
            lblFiltroCategoria = new Label();
            cmbFiltroCategoria = new ComboBox();
            lblFiltroEstado = new Label();
            cmbFiltroEstado = new ComboBox();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnFiltrar = new Button();
            btnLimpiarFiltros = new Button();
            dgvInventario = new DataGridView();
            lblResumen = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(255, 152, 0);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(880, 45);
            lblTitulo.TabIndex = 11;
            lblTitulo.Text = "?? Reporte de Inventario";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFiltroCategoria
            // 
            lblFiltroCategoria.AutoSize = true;
            lblFiltroCategoria.Font = new Font("Segoe UI", 10F);
            lblFiltroCategoria.Location = new Point(20, 60);
            lblFiltroCategoria.Name = "lblFiltroCategoria";
            lblFiltroCategoria.Size = new Size(71, 19);
            lblFiltroCategoria.TabIndex = 10;
            lblFiltroCategoria.Text = "Categoría:";
            // 
            // cmbFiltroCategoria
            // 
            cmbFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroCategoria.Font = new Font("Segoe UI", 10F);
            cmbFiltroCategoria.Location = new Point(110, 57);
            cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            cmbFiltroCategoria.Size = new Size(180, 25);
            cmbFiltroCategoria.TabIndex = 9;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Font = new Font("Segoe UI", 10F);
            lblFiltroEstado.Location = new Point(310, 60);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(53, 19);
            lblFiltroEstado.TabIndex = 8;
            lblFiltroEstado.Text = "Estado:";
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEstado.Font = new Font("Segoe UI", 10F);
            cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "Disponible", "Prestado", "En Reparación" });
            cmbFiltroEstado.Location = new Point(380, 57);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(150, 25);
            cmbFiltroEstado.TabIndex = 7;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.Location = new Point(550, 60);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(52, 19);
            lblBuscar.TabIndex = 6;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(610, 57);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(250, 25);
            txtBuscar.TabIndex = 5;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(255, 152, 0);
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(20, 95);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(150, 35);
            btnFiltrar.TabIndex = 4;
            btnFiltrar.Text = "🔍 Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += BtnFiltrar_Click;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.BackColor = Color.FromArgb(158, 158, 158);
            btnLimpiarFiltros.FlatAppearance.BorderSize = 0;
            btnLimpiarFiltros.FlatStyle = FlatStyle.Flat;
            btnLimpiarFiltros.Font = new Font("Segoe UI", 10F);
            btnLimpiarFiltros.ForeColor = Color.White;
            btnLimpiarFiltros.Location = new Point(190, 95);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(170, 35);
            btnLimpiarFiltros.TabIndex = 3;
            btnLimpiarFiltros.Text = "❌ Limpiar Filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = false;
            btnLimpiarFiltros.Click += BtnLimpiarFiltros_Click;
            // 
            // dgvInventario
            // 
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.AllowUserToDeleteRows = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.BackgroundColor = Color.White;
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Location = new Point(20, 145);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.ReadOnly = true;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.Size = new Size(840, 330);
            dgvInventario.TabIndex = 2;
            // 
            // lblResumen
            // 
            lblResumen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(0, 78, 152);
            lblResumen.Location = new Point(20, 485);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(700, 25);
            lblResumen.TabIndex = 1;
            lblResumen.Text = "Resumen: ...";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(211, 47, 47);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(740, 480);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 35);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "❌ Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FormReporteInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 525);
            Controls.Add(btnCerrar);
            Controls.Add(lblResumen);
            Controls.Add(dgvInventario);
            Controls.Add(btnLimpiarFiltros);
            Controls.Add(btnFiltrar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(cmbFiltroEstado);
            Controls.Add(lblFiltroEstado);
            Controls.Add(cmbFiltroCategoria);
            Controls.Add(lblFiltroCategoria);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormReporteInventario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reporte de Inventario";
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblFiltroCategoria;
        private ComboBox cmbFiltroCategoria;
        private Label lblFiltroEstado;
        private ComboBox cmbFiltroEstado;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnFiltrar;
        private Button btnLimpiarFiltros;
        private DataGridView dgvInventario;
        private Label lblResumen;
        private Button btnCerrar;
    }
}
