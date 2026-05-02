using Microsoft.EntityFrameworkCore;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence;

public class VecinosUnidosDbContext : DbContext
{
    public VecinosUnidosDbContext(DbContextOptions<VecinosUnidosDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Resena> Resenas => Set<Resena>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VecinosUnidosDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
