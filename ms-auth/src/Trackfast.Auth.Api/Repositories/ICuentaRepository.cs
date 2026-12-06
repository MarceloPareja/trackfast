using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

public interface ICuentaRepository
{
    Task<Cuenta?> ObtenerPorUsuarioAsync(string usuario, CancellationToken cancellationToken = default);

    Task<Cuenta?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cuenta>> ObtenerTodasAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> ObtenerPermisosAsync(Guid idRol, CancellationToken cancellationToken = default);

    Task AgregarAsync(Cuenta cuenta, CancellationToken cancellationToken = default);

    Task GuardarAsync(CancellationToken cancellationToken = default);
}
