using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

public sealed class RefreshTokenRepository(TrackfastAuthDbContext context) : IRefreshTokenRepository
{
    public Task<RefreshToken?> ObtenerPorHashAsync(
        string hash, CancellationToken cancellationToken = default) =>
        context.RefreshTokens
            .Include(token => token.Cuenta)
            .ThenInclude(cuenta => cuenta!.Rol)
            .FirstOrDefaultAsync(token => token.HashToken == hash, cancellationToken);

    public async Task AgregarAsync(RefreshToken token, CancellationToken cancellationToken = default) =>
        await context.RefreshTokens.AddAsync(token, cancellationToken);

    public Task GuardarAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
