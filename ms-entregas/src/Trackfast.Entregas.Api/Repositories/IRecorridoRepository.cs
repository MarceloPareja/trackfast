using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

public interface IRecorridoRepository
{
    Task<Recorrido?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Recorrido>> ObtenerAsync(
        Guid? idRepartidor, DateOnly? fecha, CancellationToken cancellationToken = default);

    Task AgregarAsync(Recorrido recorrido, CancellationToken cancellationToken = default);

    Task EliminarAsync(Recorrido recorrido, CancellationToken cancellationToken = default);

    Task GuardarAsync(CancellationToken cancellationToken = default);
}
