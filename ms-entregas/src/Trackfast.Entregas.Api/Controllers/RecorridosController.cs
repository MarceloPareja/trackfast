using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController]
[Route("api/entregas/recorridos")]
[Authorize(Roles = "Administrador,Supervisor,Repartidor")]
public sealed class RecorridosController(IRecorridoService service) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Administrador,Supervisor")]
    [ProducesResponseType<RecorridoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RecorridoDto>> Crear(
        [FromBody] CrearRecorridoDto dto, CancellationToken cancellationToken)
    {
        var recorrido = await service.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = recorrido.Id }, recorrido);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RecorridoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RecorridoDto>>> Listar(
        [FromQuery] Guid? idRepartidor,
        [FromQuery] DateOnly? fecha,
        CancellationToken cancellationToken) =>
        Ok(await service.ObtenerAsync(idRepartidor, fecha, cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<RecorridoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RecorridoDto>> Obtener(
        Guid id, CancellationToken cancellationToken) =>
        Ok(await service.ObtenerAsync(id, cancellationToken));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrador,Supervisor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        await service.EliminarAsync(id, cancellationToken);
        return NoContent();
    }
}
