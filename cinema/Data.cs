using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;

namespace CinemaApi.Data
{
    public class CinemaContext : DbContext
    {
        public CinemaContext(DbContextOptions<CinemaContext> options) : base(options) { }

        public DbSet<Proiezione> Proiezioni { get; set; }
        public DbSet<Biglietto> Biglietti { get; set; }
    }
}
