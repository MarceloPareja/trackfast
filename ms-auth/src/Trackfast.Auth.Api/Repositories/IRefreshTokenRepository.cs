using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObtenerPorHashAsync(string hash, CancellationToken cancellationToken = default);

    Task AgregarAsync(RefreshToken token, CancellationToken cancellationToken = default);

    Task GuardarAsync(CancellationToken cancellationToken = default);
}
