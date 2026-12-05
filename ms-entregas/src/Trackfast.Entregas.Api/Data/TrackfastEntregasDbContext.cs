using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Data;

public sealed class TrackfastEntregasDbContext(DbContextOptions<TrackfastEntregasDbContext> options)
    : DbContext(options)
{
    public DbSet<Recorrido> Recorridos => Set<Recorrido>();

    public DbSet<Entrega> Entregas => Set<Entrega>();

    public DbSet<EstadoEntrega> EstadosEntrega => Set<EstadoEntrega>();

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();

    public DbSet<EstadoPaquete> EstadosPaquete => Set<EstadoPaquete>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrackfastEntregasDbContext).Assembly);
}
