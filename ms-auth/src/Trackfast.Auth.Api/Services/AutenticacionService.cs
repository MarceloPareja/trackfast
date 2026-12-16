using System.Security.Claims;
using ec.edu.espe.trackfast.Configuration;
using ec.edu.espe.trackfast.DTOs.Autenticacion.Entrada;
using ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Utils.Mapping;
using ec.edu.espe.trackfast.Utils.Security;
using Microsoft.Extensions.Options;

namespace ec.edu.espe.trackfast.Services;

public sealed class AutenticacionService(
    ICuentaRepository cuentas,
    IRefreshTokenRepository refreshTokens,
    IPasswordHasher passwordHasher,
    ITokenJwtGenerator tokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IOptions<JwtOptions> options) : IAutenticacionService
{
    private readonly JwtOptions _options = options.Value;

    public async Task<TokenDto> IniciarSesionAsync(
        LoginDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos de la solicitud son obligatorios.");
        }

        var usuario = dto.Usuario.Trim();
        var cuenta = await cuentas.ObtenerPorUsuarioAsync(usuario, cancellationToken);
        if (cuenta is null || !passwordHasher.Verify(cuenta.HashClave, dto.Clave))
        {
            throw new CredencialesInvalidasException();
        }

        if (!cuenta.Activa)
        {
            throw new CuentaInactivaException();
        }

        cuenta.UltimoInicioSesion = DateTime.UtcNow;

        var respuesta = await CrearTokenAsync(cuenta, cancellationToken);
        await cuentas.GuardarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<TokenDto> RenovarAsync(
        RenovarTokenDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.RefreshToken))
        {
            throw new RefreshTokenInvalidoException();
        }

        var hash = refreshTokenGenerator.Hash(dto.RefreshToken);
        var actual = await refreshTokens.ObtenerPorHashAsync(hash, cancellationToken);
        if (actual is null || actual.Revocado is not null || actual.Expira <= DateTime.UtcNow)
        {
            throw new RefreshTokenInvalidoException();
        }

        var cuenta = actual.Cuenta ?? throw new RefreshTokenInvalidoException();
        if (!cuenta.Activa)
        {
            throw new CuentaInactivaException();
        }

        actual.Revocado = DateTime.UtcNow;
        var respuesta = await CrearTokenAsync(cuenta, cancellationToken);
        try { await cuentas.GuardarAsync(cancellationToken); }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException) { throw new RefreshTokenInvalidoException(); }
        return respuesta;
    }

    public async Task CerrarSesionAsync(
        string? refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        var hash = refreshTokenGenerator.Hash(refreshToken);
        var actual = await refreshTokens.ObtenerPorHashAsync(hash, cancellationToken);
        if (actual is null || actual.Revocado is not null)
        {
            return;
        }

        actual.Revocado = DateTime.UtcNow;
        try { await refreshTokens.GuardarAsync(cancellationToken); }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        { /* Otra solicitud ya revocó el mismo token; cerrar sesión sigue siendo idempotente. */ }
    }

    public async Task<CuentaDto> ObtenerCuentaAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var cuenta = await cuentas.ObtenerPorIdAsync(id, cancellationToken)
            ?? throw new CuentaNoEncontradaException(id);
        return cuenta.ToDto();
    }

    public async Task<IReadOnlyList<CuentaDto>> ObtenerCuentasAsync(
        CancellationToken cancellationToken = default)
    {
        var todas = await cuentas.ObtenerTodasAsync(cancellationToken);
        return todas.Select(cuenta => cuenta.ToDto()).ToArray();
    }

    public ValidarRespuestaDto Validar(ClaimsPrincipal principal)
    {
        var idTexto = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst("sub")?.Value;

        return new ValidarRespuestaDto
        {
            Valido = principal.Identity?.IsAuthenticated == true,
            IdCuenta = Guid.TryParse(idTexto, out var id) ? id : null,
            Usuario = principal.FindFirst(ClaimTypes.Name)?.Value,
            Rol = principal.FindFirst(ClaimTypes.Role)?.Value,
            Permisos = principal.FindAll("permiso").Select(claim => claim.Value).ToArray()
        };
    }

    private async Task<TokenDto> CrearTokenAsync(Cuenta cuenta, CancellationToken cancellationToken)
    {
        var permisos = await cuentas.ObtenerPermisosAsync(cuenta.IdRol, cancellationToken);
        var (accessToken, expira) = tokenGenerator.Generar(cuenta, permisos);
        var refreshToken = refreshTokenGenerator.Generar();

        await refreshTokens.AgregarAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            IdCuenta = cuenta.Id,
            HashToken = refreshTokenGenerator.Hash(refreshToken),
            Creado = DateTime.UtcNow,
            Expira = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        }, cancellationToken);

        return new TokenDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiraEnSegundos = (int)Math.Max(0, (expira - DateTime.UtcNow).TotalSeconds)
        };
    }
}
