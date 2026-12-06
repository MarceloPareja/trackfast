using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController]
[Route("api/entregas")]
[Authorize]
public sealed class EntregasController(IEntregaService service) : ControllerBase
{
    [HttpPost]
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
