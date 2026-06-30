using Microsoft.EntityFrameworkCore;
using Profiling.Dtos;

namespace Profiling.Context
{
    public class AdventureWorksContext : DbContext
    {
        public AdventureWorksContext(DbContextOptions<AdventureWorksContext> options) : base(options) { }

        // Registramos el DTO como un set de datos direccionable por Raw SQL
        public DbSet<OrdenResumenDTO> OrdenesResumen { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🚨 CLAVE: Indicamos que no tiene Primary Key. EF Core lo tratará como solo lectura.
            modelBuilder.Entity<OrdenResumenDTO>().HasNoKey();
        }
    }
}
