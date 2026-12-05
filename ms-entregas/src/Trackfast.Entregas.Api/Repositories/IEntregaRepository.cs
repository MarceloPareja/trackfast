using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

public interface IEntregaRepository
{
    Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AgregarAsync(Entrega entrega, CancellationToken cancellationToken = default);

    Task AgregarEstadoPaqueteAsync(
        EstadoPaquete estado, CancellationToken cancellationToken = default);

    Task GuardarAsync(CancellationToken cancellationToken = default);
}
