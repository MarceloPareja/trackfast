using Microsoft.AspNetCore.Authorization;
using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController]
[Route("api/informacion/clientes")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
public sealed class ClientesController(IClienteService service) : ControllerBase
{
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClienteDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteDto>>> ObtenerTodos(CancellationToken cancellationToken) =>
        Ok(await service.ObtenerTodosAsync(cancellationToken));

    [HttpGet("{id}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteDto>> Obtener(string id, CancellationToken cancellationToken)
    {
        var cliente = Guid.TryParse(id, out var clienteId)
            ? await service.ObtenerPorIdAsync(clienteId, cancellationToken)
            : await service.ObtenerPorCedulaAsync(id, cancellationToken);
        return Ok(cliente);
    }

    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPost]
    [ProducesResponseType<ClienteCreadoDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClienteCreadoDto>> Crear(
        [FromBody] CrearClienteDto dto, CancellationToken cancellationToken)
    {
        var creado = await service.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPatch("{id:guid}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ClienteDto>> Actualizar(
        Guid id, [FromBody] ActualizarClienteDto dto, CancellationToken cancellationToken) =>
        Ok(await service.ActualizarAsync(id, dto, cancellationToken));

    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        await service.EliminarAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/verificar")]
    [ProducesResponseType<ResultadoVerificacionDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResultadoVerificacionDto>> VerificarCodigo(
        Guid id, [FromBody] VerificarCodigoDto dto, CancellationToken cancellationToken) =>
        Ok(await service.VerificarCodigoAsync(id, dto, cancellationToken));
}
