using System.Security.Claims;
using ec.edu.espe.trackfast.DTOs.Autenticacion.Entrada;
using ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;

namespace ec.edu.espe.trackfast.Services;

public interface IAutenticacionService
{
    Task<TokenDto> IniciarSesionAsync(LoginDto dto, CancellationToken cancellationToken = default);

    Task<TokenDto> RenovarAsync(RenovarTokenDto dto, CancellationToken cancellationToken = default);

    Task CerrarSesionAsync(string? refreshToken, CancellationToken cancellationToken = default);

    Task<CuentaDto> ObtenerCuentaAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CuentaDto>> ObtenerCuentasAsync(CancellationToken cancellationToken = default);

    ValidarRespuestaDto Validar(ClaimsPrincipal principal);
}
