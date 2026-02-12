namespace Biblioteca_GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnGestionLibros = new Button();
            btnEdicionLibros = new Button();
            btnGestionPrestamos = new Button();
            btnReporteInventario = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 78, 152);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(560, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📚 Sistema de Biblioteca";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Dock = DockStyle.Top;
            lblSubtitulo.Font = new Font("Segoe UI", 11F);
            lblSubtitulo.ForeColor = Color.Gray;
            lblSubtitulo.Location = new Point(0, 60);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(560, 30);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Gestión de Inventario y Préstamos";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGestionLibros
            // 
            btnGestionLibros.BackColor = Color.FromArgb(0, 120, 215);
            btnGestionLibros.FlatAppearance.BorderSize = 0;
            btnGestionLibros.FlatStyle = FlatStyle.Flat;
            btnGestionLibros.Font = new Font("Segoe UI", 12F);
            btnGestionLibros.ForeColor = Color.White;
            btnGestionLibros.Location = new Point(130, 120);
            btnGestionLibros.Name = "btnGestionLibros";
            btnGestionLibros.Size = new Size(300, 50);
            btnGestionLibros.TabIndex = 2;
            btnGestionLibros.Text = "📖  Registrar Libros";
            btnGestionLibros.UseVisualStyleBackColor = false;
            btnGestionLibros.Click += BtnGestionLibros_Click;
            // 
            // btnEdicionLibros
            // 
            btnEdicionLibros.BackColor = Color.FromArgb(0, 150, 136);
            btnEdicionLibros.FlatAppearance.BorderSize = 0;
            btnEdicionLibros.FlatStyle = FlatStyle.Flat;
            btnEdicionLibros.Font = new Font("Segoe UI", 12F);
            btnEdicionLibros.ForeColor = Color.White;
            btnEdicionLibros.Location = new Point(130, 185);
            btnEdicionLibros.Name = "btnEdicionLibros";
            btnEdicionLibros.Size = new Size(300, 50);
            btnEdicionLibros.TabIndex = 3;
            btnEdicionLibros.Text = "✏️  Editar / Eliminar Libros";
            btnEdicionLibros.UseVisualStyleBackColor = false;
            btnEdicionLibros.Click += BtnEdicionLibros_Click;
            // 
            // btnGestionPrestamos
            // 
            btnGestionPrestamos.BackColor = Color.FromArgb(156, 39, 176);
            btnGestionPrestamos.FlatAppearance.BorderSize = 0;
            btnGestionPrestamos.FlatStyle = FlatStyle.Flat;
            btnGestionPrestamos.Font = new Font("Segoe UI", 12F);
            btnGestionPrestamos.ForeColor = Color.White;
            btnGestionPrestamos.Location = new Point(130, 250);
            btnGestionPrestamos.Name = "btnGestionPrestamos";
            btnGestionPrestamos.Size = new Size(300, 50);
            btnGestionPrestamos.TabIndex = 4;
            btnGestionPrestamos.Text = "🔄  Gestión de Préstamos";
            btnGestionPrestamos.UseVisualStyleBackColor = false;
            btnGestionPrestamos.Click += BtnGestionPrestamos_Click;
            // 
            // btnReporteInventario
            // 
            btnReporteInventario.BackColor = Color.FromArgb(255, 152, 0);
            btnReporteInventario.FlatAppearance.BorderSize = 0;
            btnReporteInventario.FlatStyle = FlatStyle.Flat;
            btnReporteInventario.Font = new Font("Segoe UI", 12F);
            btnReporteInventario.ForeColor = Color.White;
            btnReporteInventario.Location = new Point(130, 315);
            btnReporteInventario.Name = "btnReporteInventario";
            btnReporteInventario.Size = new Size(300, 50);
            btnReporteInventario.TabIndex = 5;
            btnReporteInventario.Text = "📊  Reporte de Inventario";
            btnReporteInventario.UseVisualStyleBackColor = false;
            btnReporteInventario.Click += BtnReporteInventario_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(211, 47, 47);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 12F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(130, 395);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(300, 45);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "❌  Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += BtnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(560, 470);
            Controls.Add(btnSalir);
            Controls.Add(btnReporteInventario);
            Controls.Add(btnGestionPrestamos);
            Controls.Add(btnEdicionLibros);
            Controls.Add(btnGestionLibros);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión de Biblioteca";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnGestionLibros;
        private Button btnEdicionLibros;
        private Button btnGestionPrestamos;
        private Button btnReporteInventario;
        private Button btnSalir;
    }
}
