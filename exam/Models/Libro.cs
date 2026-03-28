namespace exam.Models
{
    public class Libro
    {
        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public string ISBN { get; set; }
        public decimal PrecioVenta { get; set; }
        public int AutorId { get; set; }
        public int Stock { get; set; }
    }
}