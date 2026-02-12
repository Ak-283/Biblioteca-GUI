namespace Biblioteca_GUI.Models
{
    public class Libro
    {
        public string Isbn { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editorial { get; set; }
        public int AnioPublicacion { get; set; }
        public string Categoria { get; set; }
        public int CantidadDisponible { get; set; }
        public string Estado { get; set; }

        public Libro()
        {
            Isbn = string.Empty;
            Titulo = string.Empty;
            Autor = string.Empty;
            Editorial = string.Empty;
            AnioPublicacion = DateTime.Now.Year;
            Categoria = string.Empty;
            CantidadDisponible = 1;
            Estado = "Disponible";
        }

        public Libro(string isbn, string titulo, string autor, string editorial,
            int anioPublicacion, string categoria, int cantidadDisponible, string estado)
        {
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
            AnioPublicacion = anioPublicacion;
            Categoria = categoria;
            CantidadDisponible = cantidadDisponible;
            Estado = estado;
        }

        public void ActualizarEstado()
        {
            if (CantidadDisponible <= 0)
                Estado = "Prestado";
            else
                Estado = "Disponible";
        }
    }
}
