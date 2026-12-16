using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController]
[Route("api/entregas")]
[Authorize(Roles = "Administrador,Supervisor,Repartidor")]
public sealed class EntregasController(IEntregaService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(Guid? repartidor, string? estado, CancellationToken ct, int pagina = 1, int limite = 50) =>
        Ok(await service.ListarAsync(repartidor, estado, pagina, limite, ct));

    [HttpGet("informe")]
    [Authorize(Roles = "Administrador,Supervisor")]
    public async Task<IActionResult> Informe(Guid? repartidor, CancellationToken ct) => Ok(await service.ResumenAsync(repartidor, ct));

    [HttpGet("rastreo/{codigo}")]
    [AllowAnonymous]
    public async Task<IActionResult> Rastrear(string codigo, CancellationToken ct)
    { Response.Headers.CacheControl = "no-store"; return Ok(await service.RastrearAsync(codigo, ct)); }
    [HttpPost]
    [Authorize(Roles = "Administrador,Supervisor")]
    [ProducesResponseType<EntregaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntregaDto>> Crear(
        [FromBody] CrearEntregaDto dto, CancellationToken cancellationToken)
    {
        var entrega = await service.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = entrega.Id }, entrega);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<EntregaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntregaDto>> Obtener(
        Guid id, CancellationToken cancellationToken) =>
        Ok(await service.ObtenerAsync(id, cancellationToken));

    [HttpGet("{id:guid}/contexto")]
    [ProducesResponseType<ContextoEntregaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ContextoEntregaDto>> ObtenerContexto(
        Guid id, CancellationToken cancellationToken) =>
        Ok(await service.ObtenerContextoAsync(id, cancellationToken));

    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType<EntregaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EntregaDto>> CambiarEstado(
        Guid id, [FromBody] CambiarEstadoEntregaDto dto, CancellationToken cancellationToken) =>
        Ok(await service.CambiarEstadoAsync(id, dto, cancellationToken));

    [HttpPost("{id:guid}/incidencias")]
    [ProducesResponseType<IncidenciaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<IncidenciaDto>> ReportarIncidencia(
        Guid id, [FromBody] CrearIncidenciaDto dto, CancellationToken cancellationToken)
    {
        var incidencia = await service.ReportarIncidenciaAsync(id, dto, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, incidencia);
    }

    [HttpPost("{id:guid}/confirmar")]
    [ProducesResponseType<EntregaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EntregaDto>> Confirmar(
        Guid id, [FromBody] ConfirmarEntregaDto dto, CancellationToken cancellationToken) =>
        Ok(await service.ConfirmarAsync(id, dto, cancellationToken));
}
