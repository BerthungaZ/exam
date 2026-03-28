namespace exam.Models
{
    public class Venta
    {
        public int VentaId { get; set; }
        public int LibroId { get; set; }
        public DateTime FechaVenta { get; set; }
        public int Cantidad { get; set; }
    }
}