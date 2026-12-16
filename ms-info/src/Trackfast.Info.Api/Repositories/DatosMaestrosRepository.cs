using System.Linq.Expressions;
using ec.edu.espe.trackfast.Data;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public interface IDatosMaestrosRepository<T> where T : class
{
    Task<T?> BuscarAsync(Expression<Func<T, bool>> filtro, CancellationToken ct);
    Task<IReadOnlyList<T>> ListarAsync(int pagina, int limite, CancellationToken ct);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken ct);
    void Agregar(T entidad);
    void Eliminar(T entidad);
    Task GuardarAsync(CancellationToken ct);
}

public sealed class DatosMaestrosRepository<T>(TrackfastInfoDbContext context) : IDatosMaestrosRepository<T> where T : class
{
    public Task<T?> BuscarAsync(Expression<Func<T, bool>> filtro, CancellationToken ct) =>
        context.Set<T>().FirstOrDefaultAsync(filtro, ct);
    public async Task<IReadOnlyList<T>> ListarAsync(int pagina, int limite, CancellationToken ct) =>
        await context.Set<T>().OrderBy(x => EF.Property<Guid>(x, "Id")).Skip((pagina - 1) * limite).Take(limite).ToListAsync(ct);
    public Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken ct) => context.Set<T>().AnyAsync(filtro, ct);
    public void Agregar(T entidad) => context.Set<T>().Add(entidad);
    public void Eliminar(T entidad) => context.Set<T>().Remove(entidad);
    public Task GuardarAsync(CancellationToken ct) => context.SaveChangesAsync(ct);
}
