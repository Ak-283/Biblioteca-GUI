using Biblioteca_GUI.Data;
using Biblioteca_GUI.Models;

namespace Biblioteca_GUI
{
    public partial class FormEdicionLibros : Form
    {
        private string? isbnSeleccionado;

        public FormEdicionLibros()
        {
            InitializeComponent();
            ActualizarGrid(BibliotecaDataStore.Libros);
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(termino))
            {
                ActualizarGrid(BibliotecaDataStore.Libros);
            }
            else
            {
                var resultados = BibliotecaDataStore.BuscarLibros(termino);
                ActualizarGrid(resultados);
                if (resultados.Count == 0)
                    MessageBox.Show("No se encontraron libros con ese criterio.", "Sin Resultados",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var row = dgvLibros.Rows[e.RowIndex];
                isbnSeleccionado = row.Cells["Isbn"].Value?.ToString();
                var libro = BibliotecaDataStore.BuscarLibroPorIsbn(isbnSeleccionado ?? "");
                if (libro == null) return;

                txtIsbn.Text = libro.Isbn;
                txtTituloLibro.Text = libro.Titulo;
                txtAutor.Text = libro.Autor;
                txtEditorial.Text = libro.Editorial;
                nudAnio.Value = libro.AnioPublicacion;
                cmbCategoria.SelectedItem = libro.Categoria;
                nudCantidad.Value = libro.CantidadDisponible;
                cmbEstado.SelectedItem = libro.Estado;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar libro: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(isbnSeleccionado))
                {
                    MessageBox.Show("Seleccione un libro de la lista para editar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidarEdicion())
                    return;

                var libro = BibliotecaDataStore.BuscarLibroPorIsbn(isbnSeleccionado);
                if (libro == null) return;

                libro.Titulo = txtTituloLibro.Text.Trim();
                libro.Autor = txtAutor.Text.Trim();
                libro.Editorial = txtEditorial.Text.Trim();
                libro.AnioPublicacion = (int)nudAnio.Value;
                libro.Categoria = cmbCategoria.SelectedItem!.ToString()!;
                libro.CantidadDisponible = (int)nudCantidad.Value;
                libro.Estado = cmbEstado.SelectedItem!.ToString()!;

                MessageBox.Show("Libro actualizado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarGrid(BibliotecaDataStore.Libros);
                LimpiarEdicion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(isbnSeleccionado))
                {
                    MessageBox.Show("Seleccione un libro de la lista para eliminar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resultado = MessageBox.Show(
                    $"¿Está seguro que desea eliminar el libro con ISBN '{isbnSeleccionado}'?",
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    BibliotecaDataStore.EliminarLibro(isbnSeleccionado);
                    MessageBox.Show("Libro eliminado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarGrid(BibliotecaDataStore.Libros);
                    LimpiarEdicion();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidarEdicion()
        {
            if (string.IsNullOrWhiteSpace(txtTituloLibro.Text))
            {
                MessageBox.Show("El título no puede estar vacío.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("El autor no puede estar vacío.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEditorial.Text))
            {
                MessageBox.Show("La editorial no puede estar vacía.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LimpiarEdicion()
        {
            isbnSeleccionado = null;
            txtIsbn.Clear();
            txtTituloLibro.Clear();
            txtAutor.Clear();
            txtEditorial.Clear();
            nudAnio.Value = DateTime.Now.Year;
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            nudCantidad.Value = 1;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
        }

        private void ActualizarGrid(List<Libro> libros)
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = libros
                .Select(l => new
                {
                    l.Isbn,
                    l.Titulo,
                    l.Autor,
                    l.Editorial,
                    Año = l.AnioPublicacion,
                    l.Categoria,
                    Cantidad = l.CantidadDisponible,
                    l.Estado
                }).ToList();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
