using Biblioteca_GUI.Models;

namespace Biblioteca_GUI.Data
{
    public static class BibliotecaDataStore
    {
        public static List<Libro> Libros { get; set; } = new();
        public static List<Prestamo> Prestamos { get; set; } = new();

        public static void AgregarLibro(Libro libro)
        {
            Libros.Add(libro);
        }

        public static bool EliminarLibro(string isbn)
        {
            var libro = Libros.FirstOrDefault(l => l.Isbn == isbn);
            if (libro != null)
            {
                Libros.Remove(libro);
                return true;
            }
            return false;
        }

        public static Libro? BuscarLibroPorIsbn(string isbn)
        {
            return Libros.FirstOrDefault(l => l.Isbn == isbn);
        }

        public static List<Libro> BuscarLibros(string termino)
        {
            string terminoLower = termino.ToLower();
            return Libros.Where(l =>
                l.Titulo.ToLower().Contains(terminoLower) ||
                l.Autor.ToLower().Contains(terminoLower) ||
                l.Isbn.ToLower().Contains(terminoLower)).ToList();
        }

        public static List<Libro> FiltrarPorCategoria(string categoria)
        {
            if (string.IsNullOrEmpty(categoria) || categoria == "Todas")
                return Libros;
            return Libros.Where(l => l.Categoria == categoria).ToList();
        }

        public static List<Libro> FiltrarPorDisponibilidad(string estado)
        {
            if (string.IsNullOrEmpty(estado) || estado == "Todos")
                return Libros;
            return Libros.Where(l => l.Estado == estado).ToList();
        }

        public static void AgregarPrestamo(Prestamo prestamo)
        {
            Prestamos.Add(prestamo);
        }

        public static List<Prestamo> ObtenerPrestamosActivos()
        {
            foreach (var prestamo in Prestamos)
                prestamo.ActualizarEstado();
            return Prestamos.Where(p => p.Estado == "Activo" || p.Estado == "Vencido").ToList();
        }

        public static List<string> ObtenerCategorias()
        {
            return Libros.Select(l => l.Categoria).Distinct().OrderBy(c => c).ToList();
        }
    }
}
