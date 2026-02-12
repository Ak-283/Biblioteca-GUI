using Biblioteca_GUI.Data;
using Biblioteca_GUI.Models;

namespace Biblioteca_GUI
{
    public partial class FormGestionLibros : Form
    {
        public FormGestionLibros()
        {
            InitializeComponent();
            cmbCategoria.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            ActualizarGrid();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                if (BibliotecaDataStore.BuscarLibroPorIsbn(txtIsbn.Text.Trim()) != null)
                {
                    MessageBox.Show("Ya existe un libro con ese ISBN.", "ISBN Duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var libro = new Libro(
                    txtIsbn.Text.Trim(),
                    txtTitulo.Text.Trim(),
                    txtAutor.Text.Trim(),
                    txtEditorial.Text.Trim(),
                    (int)nudAnio.Value,
                    cmbCategoria.SelectedItem!.ToString()!,
                    (int)nudCantidad.Value,
                    cmbEstado.SelectedItem!.ToString()!
                );

                BibliotecaDataStore.AgregarLibro(libro);
                MessageBox.Show("Libro registrado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                ActualizarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar el libro: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtIsbn.Text))
            {
                MessageBox.Show("Debe ingresar el ISBN.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIsbn.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Debe ingresar el título.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Debe ingresar el autor.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAutor.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEditorial.Text))
            {
                MessageBox.Show("Debe ingresar la editorial.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEditorial.Focus();
                return false;
            }
            if (cmbCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbEstado.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un estado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LimpiarCampos()
        {
            txtIsbn.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtEditorial.Clear();
            nudAnio.Value = DateTime.Now.Year;
            cmbCategoria.SelectedIndex = 0;
            nudCantidad.Value = 1;
            cmbEstado.SelectedIndex = 0;
            txtIsbn.Focus();
        }

        private void ActualizarGrid()
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = BibliotecaDataStore.Libros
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
    }
}
