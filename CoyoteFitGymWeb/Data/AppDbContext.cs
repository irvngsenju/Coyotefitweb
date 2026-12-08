using CoyoteFitGymWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace CoyoteFitGymWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Socio> Socios { get; set; }
        public DbSet<Rutina> Rutinas { get; set; }
        public DbSet<EjercicioRutina> EjerciciosRutina { get; set; }
       
    }
}
