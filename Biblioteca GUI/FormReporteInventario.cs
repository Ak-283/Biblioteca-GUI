using Biblioteca_GUI.Data;
using Biblioteca_GUI.Models;

namespace Biblioteca_GUI
{
    public partial class FormReporteInventario : Form
    {
        public FormReporteInventario()
        {
            InitializeComponent();
            CargarCategorias();
            cmbFiltroEstado.SelectedIndex = 0;
            ActualizarReporte(BibliotecaDataStore.Libros);
        }

        private void CargarCategorias()
        {
            cmbFiltroCategoria.Items.Clear();
            cmbFiltroCategoria.Items.Add("Todas");
            foreach (var categoria in BibliotecaDataStore.ObtenerCategorias())
            {
                cmbFiltroCategoria.Items.Add(categoria);
            }
            cmbFiltroCategoria.SelectedIndex = 0;
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                var resultados = BibliotecaDataStore.Libros.AsEnumerable();

                string categoriaSeleccionada = cmbFiltroCategoria.SelectedItem?.ToString() ?? "Todas";
                if (categoriaSeleccionada != "Todas")
                    resultados = resultados.Where(l => l.Categoria == categoriaSeleccionada);

                string estadoSeleccionado = cmbFiltroEstado.SelectedItem?.ToString() ?? "Todos";
                if (estadoSeleccionado != "Todos")
                    resultados = resultados.Where(l => l.Estado == estadoSeleccionado);

                string busqueda = txtBuscar.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(busqueda))
                {
                    resultados = resultados.Where(l =>
                        l.Titulo.ToLower().Contains(busqueda) ||
                        l.Autor.ToLower().Contains(busqueda) ||
                        l.Isbn.ToLower().Contains(busqueda));
                }

                var listaFiltrada = resultados.ToList();
                ActualizarReporte(listaFiltrada);

                if (listaFiltrada.Count == 0)
                    MessageBox.Show("No se encontraron libros con los filtros aplicados.",
                        "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            cmbFiltroCategoria.SelectedIndex = 0;
            cmbFiltroEstado.SelectedIndex = 0;
            txtBuscar.Clear();
            ActualizarReporte(BibliotecaDataStore.Libros);
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ActualizarReporte(List<Libro> libros)
        {
            dgvInventario.DataSource = null;
            dgvInventario.DataSource = libros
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

            int totalLibros = libros.Count;
            int totalCopias = libros.Sum(l => l.CantidadDisponible);
            int disponibles = libros.Count(l => l.Estado == "Disponible");
            int prestados = libros.Count(l => l.Estado == "Prestado");

            lblResumen.Text = $"Total: {totalLibros} libros | {totalCopias} copias disponibles | " +
                              $"Disponibles: {disponibles} | Prestados: {prestados}";

            // Color coding for status
            foreach (DataGridViewRow row in dgvInventario.Rows)
            {
                string? estado = row.Cells["Estado"].Value?.ToString();
                switch (estado)
                {
                    case "Disponible":
                        row.Cells["Estado"].Style.ForeColor = Color.Green;
                        row.Cells["Estado"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        break;
                    case "Prestado":
                        row.Cells["Estado"].Style.ForeColor = Color.FromArgb(211, 47, 47);
                        row.Cells["Estado"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        break;
                    case "En Reparación":
                        row.Cells["Estado"].Style.ForeColor = Color.FromArgb(255, 152, 0);
                        row.Cells["Estado"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        break;
                }
            }
        }
    }
}
