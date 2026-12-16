using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

public interface IEntregaRepository
{
    Task<int> PendientesAntesAsync(Entrega entrega, CancellationToken cancellationToken = default);
    Task<ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken cancellationToken = default);
    Task<Entrega?> ObtenerPorRastreoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entrega>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken cancellationToken = default);
    Task<int> ContarActivasAsync(Guid repartidor, CancellationToken cancellationToken = default);
    Task<bool> PaqueteAsignadoAsync(Guid paquete, CancellationToken cancellationToken = default);
    Task<T> ConBloqueoAsignacionAsync<T>(Guid repartidor, Func<Task<T>> operacion, CancellationToken cancellationToken = default);
    Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AgregarAsync(Entrega entrega, CancellationToken cancellationToken = default);

    Task AgregarEstadoPaqueteAsync(
        EstadoPaquete estado, CancellationToken cancellationToken = default);

    Task GuardarAsync(CancellationToken cancellationToken = default);
}
