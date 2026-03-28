using exam.Data;
using exam.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace exam.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        //POST: Registrar venta
        [HttpPost("registrar")]
        public IActionResult RegistrarVenta([FromBody] Venta venta)
        {
            if (venta.FechaVenta.Date != DateTime.Now.Date)
                return BadRequest("La fecha debe ser la actual");

            var libro = _context.Libros.Find(venta.LibroId);

            if (libro == null)
                return NotFound("Libro no existe");

            if (libro.Stock < venta.Cantidad)
                return BadRequest("No hay suficiente stock");

            libro.Stock -= venta.Cantidad;

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            return Ok("Venta registrada correctamente");
        }

        //GET para probar en navegador
        [HttpGet("test")]
        public IActionResult Test()
        {
            var venta = new Venta
            {
                LibroId = 1,
                FechaVenta = DateTime.Now,
                Cantidad = 2
            };

            var libro = _context.Libros.Find(1);

            if (libro == null)
                return NotFound("Libro no existe");

            if (libro.Stock < venta.Cantidad)
                return BadRequest("No hay suficiente stock");

            libro.Stock -= venta.Cantidad;

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            return Ok("Venta registrada desde navegador");
        }

        //GET: Consultar venta
        [HttpGet("venta/{ventaId}")]
        public IActionResult ObtenerVenta(int ventaId)
        {
            var venta = _context.Ventas
                .Where(v => v.VentaId == ventaId)
                .Select(v => new
                {
                    v.VentaId,
                    v.FechaVenta,
                    v.Cantidad,
                    Libro = _context.Libros
                        .Where(l => l.LibroId == v.LibroId)
                        .Select(l => new
                        {
                            l.Titulo,
                            l.ISBN,
                            l.PrecioVenta
                        })
                        .FirstOrDefault()
                })
                .FirstOrDefault();

            if (venta == null)
                return NotFound("Venta no encontrada");

            return Ok(venta);
        }

        //GET: Total con descuento
        [HttpGet("total/{ventaId}")]
        public IActionResult CalcularTotal(int ventaId)
        {
            var venta = _context.Ventas.Find(ventaId);
            if (venta == null)
                return NotFound("Venta no encontrada");

            var libro = _context.Libros.Find(venta.LibroId);
            if (libro == null)
                return NotFound("Libro no encontrado");

            decimal total = libro.PrecioVenta * venta.Cantidad;
            decimal descuento = 0;

            if (venta.FechaVenta.Month == 12)
                descuento = total * 0.15m;

            if (total >= 5000)
                descuento = total * 0.25m;

            return Ok(new
            {
                Total = total,
                Descuento = descuento,
                TotalFinal = total - descuento
            });
        }
    }
}