using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Data;

public sealed class TrackfastAuthDbContext(DbContextOptions<TrackfastAuthDbContext> options)
    : DbContext(options)
{
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();

    public DbSet<Rol> Roles => Set<Rol>();

    public DbSet<Permiso> Permisos => Set<Permiso>();

    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrackfastAuthDbContext).Assembly);
}
