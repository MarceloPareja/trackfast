using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Data;

/// <summary>
/// Contexto de datos del microservicio de información.
/// Cada entidad concreta se mapea a su propia tabla; la clase base
/// <see cref="Persona"/> no se registra ni genera una tabla en la BD.
/// </summary>
public class TrackfastInfoDbContext : DbContext
{
    public TrackfastInfoDbContext(DbContextOptions<TrackfastInfoDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Repartidor> Repartidores => Set<Repartidor>();
    public DbSet<Paquete> Paquetes => Set<Paquete>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrackfastInfoDbContext).Assembly);
    }
}
