using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public sealed class EntregaRepository(TrackfastEntregasDbContext context) : IEntregaRepository
{
    public Task<int> PendientesAntesAsync(Entrega entrega, CancellationToken cancellationToken = default) =>
        context.Entregas.CountAsync(x => x.IdRecorrido == entrega.IdRecorrido && x.Id != entrega.Id
            && x.Asignada < entrega.Asignada && x.Estado != EstadosEntrega.Completada && x.Estado != EstadosEntrega.Cancelada, cancellationToken);

    public async Task<ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken cancellationToken = default)
    {
        var query = context.Entregas.AsNoTracking().AsQueryable();
        if (repartidor.HasValue) query = query.Where(x => x.Recorrido!.IdRepartidorRef == repartidor.Value);
        return await query.GroupBy(x => 1).Select(g => new ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto
        {
            Total = g.Count(), Entregadas = g.Count(x => x.Estado == EstadosEntrega.Completada),
            Pendientes = g.Count(x => x.Estado != EstadosEntrega.Completada && x.Estado != EstadosEntrega.Cancelada),
            Retrasadas = g.Count(x => x.Estado == EstadosEntrega.Retrasada), ConIncidencias = g.Count(x => x.Incidencias.Any())
        }).FirstOrDefaultAsync(cancellationToken) ?? new();
    }
    public Task<Entrega?> ObtenerPorRastreoAsync(string codigo, CancellationToken cancellationToken = default) =>
        context.Entregas.AsNoTracking().Include(x => x.Recorrido).Include(x => x.Incidencias)
            .FirstOrDefaultAsync(x => x.CodigoRastreo == codigo, cancellationToken);

    public async Task<IReadOnlyList<Entrega>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken cancellationToken = default)
    {
        var query = context.Entregas.AsNoTracking().Include(x => x.Recorrido).AsQueryable();
        if (repartidor.HasValue) query = query.Where(x => x.Recorrido!.IdRepartidorRef == repartidor.Value);
        if (estado is not null) query = query.Where(x => x.Estado == estado);
        return await query.OrderByDescending(x => x.Asignada).ThenBy(x => x.Id).Skip((pagina - 1) * limite).Take(limite).ToListAsync(cancellationToken);
    }

    public Task<int> ContarActivasAsync(Guid repartidor, CancellationToken cancellationToken = default) =>
        context.Entregas.CountAsync(x => x.Recorrido!.IdRepartidorRef == repartidor
            && x.Estado != EstadosEntrega.Completada && x.Estado != EstadosEntrega.Cancelada, cancellationToken);

    public Task<bool> PaqueteAsignadoAsync(Guid paquete, CancellationToken cancellationToken = default) =>
        context.Entregas.AnyAsync(x => x.IdPaqueteRef == paquete && x.Estado != EstadosEntrega.Completada
            && x.Estado != EstadosEntrega.Cancelada, cancellationToken);

    public async Task<T> ConBloqueoAsignacionAsync<T>(Guid repartidor, Func<Task<T>> operacion, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        // El bloqueo vive dentro de la transacción y serializa asignaciones del mismo repartidor.
        await context.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({repartidor.ToString()}, 0))", cancellationToken);
        var resultado = await operacion();
        await transaction.CommitAsync(cancellationToken);
        return resultado;
    }
    public Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Entregas
            .AsSplitQuery()
            .Include(entrega => entrega.Recorrido)
            .Include(entrega => entrega.Estados)
            .Include(entrega => entrega.Incidencias)
            .FirstOrDefaultAsync(entrega => entrega.Id == id, cancellationToken);

    public async Task AgregarAsync(Entrega entrega, CancellationToken cancellationToken = default) =>
        await context.Entregas.AddAsync(entrega, cancellationToken);

    public async Task AgregarEstadoPaqueteAsync(
        EstadoPaquete estado, CancellationToken cancellationToken = default) =>
        await context.EstadosPaquete.AddAsync(estado, cancellationToken);

    public async Task GuardarAsync(CancellationToken cancellationToken = default)
    {
        context.ChangeTracker.DetectChanges();
        foreach (var incidencia in context.ChangeTracker.Entries<Incidencia>().Where(x => x.State == EntityState.Added).ToArray())
        {
            var entrega = context.ChangeTracker.Entries<Entrega>().FirstOrDefault(x => x.Entity.Id == incidencia.Entity.IdEntrega);
            // Una incidencia también modifica el agregado: fuerza la comprobación
            // de xmin aunque el estado ya fuera Retrasada. Impide agregarla sobre
            // una entrega finalizada por otra solicitud después de haberla leído.
            if (entrega is not null && entrega.State != EntityState.Added)
                entrega.Property(x => x.Estado).IsModified = true;
        }
        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException)
        { throw new ec.edu.espe.trackfast.Exceptions.ReglaNegocioException("La entrega fue modificada por otra operación. Consulte su estado y reintente."); }
        catch (DbUpdateException error) when (error.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        { throw new ec.edu.espe.trackfast.Exceptions.ReglaNegocioException("El paquete ya está asignado o el código está registrado."); }
    }
}
