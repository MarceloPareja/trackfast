using ec.edu.espe.trackfast.DTOs.Autenticacion.Entrada;
using ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController]
[Route("api/autenticacion")]
[Authorize]
public sealed class AutenticacionController(IAutenticacionService service) : ControllerBase
{
    [HttpPost("iniciar-sesion")]
    [AllowAnonymous]
    [ProducesResponseType<TokenDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> IniciarSesion(
        [FromBody] LoginDto dto, CancellationToken cancellationToken) =>
        Ok(await service.IniciarSesionAsync(dto, cancellationToken));

    [HttpPost("renovar")]
    [AllowAnonymous]
    [ProducesResponseType<TokenDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> Renovar(
        [FromBody] RenovarTokenDto dto, CancellationToken cancellationToken) =>
        Ok(await service.RenovarAsync(dto, cancellationToken));

    [HttpPost("cerrar-sesion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CerrarSesion(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RenovarTokenDto? dto,
        CancellationToken cancellationToken)
    {
        await service.CerrarSesionAsync(dto?.RefreshToken, cancellationToken);
        return NoContent();
    }

    [HttpPost("validar")]
    [ProducesResponseType<ValidarRespuestaDto>(StatusCodes.Status200OK)]
    public ActionResult<ValidarRespuestaDto> Validar() => Ok(service.Validar(User));

    [HttpGet("cuentas")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<IReadOnlyList<CuentaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CuentaDto>>> ObtenerCuentas(
        CancellationToken cancellationToken) =>
        Ok(await service.ObtenerCuentasAsync(cancellationToken));

    [HttpGet("cuentas/{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<CuentaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CuentaDto>> ObtenerCuenta(
        Guid id, CancellationToken cancellationToken) =>
        Ok(await service.ObtenerCuentaAsync(id, cancellationToken));
}
