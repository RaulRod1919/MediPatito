using CasoPractico1_JoseRaulRodriguez.Models;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico1_JoseRaulRodriguez.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ServiciosModel> SERVICIOS { get; set; }

        public DbSet<CitasModel> CITAS { get; set; }

    }
}
