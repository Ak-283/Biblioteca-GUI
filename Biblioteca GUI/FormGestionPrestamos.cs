using Biblioteca_GUI.Data;
using Biblioteca_GUI.Models;

namespace Biblioteca_GUI
{
    public partial class FormGestionPrestamos : Form
    {
        public FormGestionPrestamos()
        {
            InitializeComponent();
            CargarLibrosDisponibles();
            ActualizarFechaDevolucion();
            ActualizarGridPrestamos();
        }

        private void CargarLibrosDisponibles()
        {
            cmbLibros.Items.Clear();
            var librosDisponibles = BibliotecaDataStore.Libros
                .Where(l => l.CantidadDisponible > 0 && l.Estado != "En Reparación")
                .ToList();

            foreach (var libro in librosDisponibles)
            {
                cmbLibros.Items.Add($"{libro.Isbn} - {libro.Titulo}");
            }

            if (cmbLibros.Items.Count > 0)
                cmbLibros.SelectedIndex = 0;
        }

        private void DtpFechaPrestamo_ValueChanged(object sender, EventArgs e)
        {
            ActualizarFechaDevolucion();
        }

        private void ActualizarFechaDevolucion()
        {
            txtFechaDevolucion.Text = dtpFechaPrestamo.Value.AddDays(15).ToShortDateString();
        }

        private void BtnRegistrarPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLibros.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar un libro.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Debe ingresar el nombre del usuario.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                string seleccion = cmbLibros.SelectedItem!.ToString()!;
                string isbn = seleccion.Split(" - ")[0];

                var libro = BibliotecaDataStore.BuscarLibroPorIsbn(isbn);
                if (libro == null)
                {
                    MessageBox.Show("No se encontró el libro seleccionado.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (libro.CantidadDisponible <= 0)
                {
                    MessageBox.Show("Este libro no tiene copias disponibles.", "Sin Disponibilidad",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var prestamo = new Prestamo(isbn, txtUsuario.Text.Trim(), dtpFechaPrestamo.Value);
                BibliotecaDataStore.AgregarPrestamo(prestamo);

                libro.CantidadDisponible--;
                libro.ActualizarEstado();

                MessageBox.Show(
                    $"Préstamo registrado exitosamente.\n" +
                    $"ID: {prestamo.IdPrestamo}\n" +
                    $"Devolución esperada: {prestamo.FechaDevolucionEsperada:dd/MM/yyyy}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtUsuario.Clear();
                CargarLibrosDisponibles();
                ActualizarGridPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar préstamo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPrestamos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un préstamo para devolver.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = dgvPrestamos.SelectedRows[0];
                int idPrestamo = (int)row.Cells["Id"].Value;

                var prestamo = BibliotecaDataStore.Prestamos
                    .FirstOrDefault(p => p.IdPrestamo == idPrestamo);

                if (prestamo == null || prestamo.Estado == "Devuelto")
                {
                    MessageBox.Show("El préstamo seleccionado ya fue devuelto o no existe.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                prestamo.Devolver();

                var libro = BibliotecaDataStore.BuscarLibroPorIsbn(prestamo.IsbnLibro);
                if (libro != null)
                {
                    libro.CantidadDisponible++;
                    libro.ActualizarEstado();
                }

                MessageBox.Show("Devolución registrada exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarLibrosDisponibles();
                ActualizarGridPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar devolución: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ActualizarGridPrestamos()
        {
            var prestamosActivos = BibliotecaDataStore.ObtenerPrestamosActivos();
            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = prestamosActivos
                .Select(p => new
                {
                    Id = p.IdPrestamo,
                    ISBN = p.IsbnLibro,
                    Libro = BibliotecaDataStore.BuscarLibroPorIsbn(p.IsbnLibro)?.Titulo ?? "N/A",
                    Usuario = p.NombreUsuario,
                    Prestamo = p.FechaPrestamo.ToShortDateString(),
                    Devolución = p.FechaDevolucionEsperada.ToShortDateString(),
                    p.Estado
                }).ToList();

            // Alerta visual para préstamos vencidos
            foreach (DataGridViewRow row in dgvPrestamos.Rows)
            {
                if (row.Cells["Estado"].Value?.ToString() == "Vencido")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 205, 210);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(183, 28, 28);
                }
            }
        }
    }
}
