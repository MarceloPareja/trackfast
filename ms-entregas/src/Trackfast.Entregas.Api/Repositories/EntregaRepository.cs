using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public sealed class EntregaRepository(TrackfastEntregasDbContext context) : IEntregaRepository
{
    public Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Entregas
            .Include(entrega => entrega.Recorrido)
            .Include(entrega => entrega.Estados)
            .Include(entrega => entrega.Incidencias)
            .FirstOrDefaultAsync(entrega => entrega.Id == id, cancellationToken);

    public async Task AgregarAsync(Entrega entrega, CancellationToken cancellationToken = default) =>
        await context.Entregas.AddAsync(entrega, cancellationToken);

    public async Task AgregarEstadoPaqueteAsync(
        EstadoPaquete estado, CancellationToken cancellationToken = default) =>
        await context.EstadosPaquete.AddAsync(estado, cancellationToken);

    public Task GuardarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
