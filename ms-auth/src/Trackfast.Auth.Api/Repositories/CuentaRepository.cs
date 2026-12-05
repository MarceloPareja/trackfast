using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public sealed class CuentaRepository(TrackfastAuthDbContext context) : ICuentaRepository
{
    public Task<Cuenta?> ObtenerPorUsuarioAsync(string usuario, CancellationToken cancellationToken = default) =>
        context.Cuentas
            .Include(cuenta => cuenta.Rol)
            .FirstOrDefaultAsync(cuenta => cuenta.Usuario == usuario, cancellationToken);

    public Task<Cuenta?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Cuentas
            .Include(cuenta => cuenta.Rol)
            .FirstOrDefaultAsync(cuenta => cuenta.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Cuenta>> ObtenerTodasAsync(CancellationToken cancellationToken = default) =>
        await context.Cuentas
            .Include(cuenta => cuenta.Rol)
            .OrderBy(cuenta => cuenta.Usuario)
            .ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> ObtenerPermisosAsync(
        Guid idRol, CancellationToken cancellationToken = default) =>
        await context.RolesPermisos
            .Where(rolPermiso => rolPermiso.IdRol == idRol)
            .Select(rolPermiso => rolPermiso.Permiso!.Codigo)
            .Distinct()
            .OrderBy(codigo => codigo)
            .ToArrayAsync(cancellationToken);

    public async Task AgregarAsync(Cuenta cuenta, CancellationToken cancellationToken = default) =>
        await context.Cuentas.AddAsync(cuenta, cancellationToken);

    public Task GuardarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
