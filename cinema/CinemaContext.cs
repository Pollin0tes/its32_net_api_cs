using Microsoft.EntityFrameworkCore;

public class CinemaContext : DbContext
{
    public CinemaContext(DbContextOptions<CinemaContext> options) : base(options) { }

    public DbSet<Proiezione> Proiezioni { get; set; }
    public DbSet<Biglietto> Biglietti { get; set; }
}
