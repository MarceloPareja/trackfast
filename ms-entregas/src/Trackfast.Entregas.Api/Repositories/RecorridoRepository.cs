using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public sealed class RecorridoRepository(TrackfastEntregasDbContext context) : IRecorridoRepository
{
    public Task<Recorrido?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Recorridos
            .Include(recorrido => recorrido.Entregas)
            .FirstOrDefaultAsync(recorrido => recorrido.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Recorrido>> ObtenerAsync(
        Guid? idRepartidor, DateOnly? fecha, CancellationToken cancellationToken = default)
    {
        var consulta = context.Recorridos
            .Include(recorrido => recorrido.Entregas)
            .AsQueryable();

        if (idRepartidor is not null)
        {
            consulta = consulta.Where(recorrido => recorrido.IdRepartidorRef == idRepartidor);
        }

        if (fecha is not null)
        {
            consulta = consulta.Where(recorrido => recorrido.Fecha == fecha);
        }

        return await consulta
            .OrderByDescending(recorrido => recorrido.Fecha)
            .ToArrayAsync(cancellationToken);
    }

    public async Task AgregarAsync(Recorrido recorrido, CancellationToken cancellationToken = default) =>
        await context.Recorridos.AddAsync(recorrido, cancellationToken);

    public Task EliminarAsync(Recorrido recorrido, CancellationToken cancellationToken = default)
    {
        context.Recorridos.Remove(recorrido);
        return Task.CompletedTask;
    }

    public Task GuardarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
