namespace Biblioteca_GUI.Models
{
    public class Prestamo
    {
        private static int contadorId = 1;

        public int IdPrestamo { get; set; }
        public string IsbnLibro { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEsperada { get; set; }
        public string Estado { get; set; }

        public Prestamo()
        {
            IdPrestamo = contadorId++;
            IsbnLibro = string.Empty;
            NombreUsuario = string.Empty;
            FechaPrestamo = DateTime.Now;
            FechaDevolucionEsperada = DateTime.Now.AddDays(15);
            Estado = "Activo";
        }

        public Prestamo(string isbnLibro, string nombreUsuario, DateTime fechaPrestamo)
        {
            IdPrestamo = contadorId++;
            IsbnLibro = isbnLibro;
            NombreUsuario = nombreUsuario;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucionEsperada = fechaPrestamo.AddDays(15);
            Estado = "Activo";
        }

        public bool EstaVencido()
        {
            return Estado == "Activo" && DateTime.Now > FechaDevolucionEsperada;
        }

        public void Devolver()
        {
            Estado = "Devuelto";
        }

        public void ActualizarEstado()
        {
            if (Estado == "Activo" && DateTime.Now > FechaDevolucionEsperada)
                Estado = "Vencido";
        }
    }
}
