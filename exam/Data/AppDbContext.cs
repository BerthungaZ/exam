using exam.Models;
using Microsoft.EntityFrameworkCore;

namespace exam.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Venta> Ventas { get; set; }
    }
}