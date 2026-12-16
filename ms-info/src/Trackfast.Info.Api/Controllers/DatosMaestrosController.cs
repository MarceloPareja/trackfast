using Microsoft.AspNetCore.Authorization;
using ec.edu.espe.trackfast.DTOs;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Controllers;

[ApiController, Route("api/informacion/repartidores")]
public sealed class RepartidoresController(RepartidorService service) : ControllerBase
{
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpGet] public async Task<IActionResult> Listar(CancellationToken ct, int pagina = 1, int limite = 50) => Ok(await service.ListarAsync(pagina, limite, ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> Obtener(Guid id, CancellationToken ct) => Ok(await service.ObtenerAsync(id, ct));
    [HttpGet("codigo/{codigo}")] public async Task<IActionResult> PorCodigo(string codigo, CancellationToken ct) => Ok(await service.PorCodigoAsync(codigo, ct));
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPost] public async Task<IActionResult> Crear(RepartidorEntrada dto, CancellationToken ct)
    { var creado = await service.GuardarAsync(null, dto, ct); return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado); }
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPut("{id:guid}")] public async Task<IActionResult> Actualizar(Guid id, RepartidorEntrada dto, CancellationToken ct) => Ok(await service.GuardarAsync(id, dto, ct));
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/informacion/paquetes")]
public sealed class PaquetesController(PaqueteService service) : ControllerBase
{
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpGet] public async Task<IActionResult> Listar(CancellationToken ct, int pagina = 1, int limite = 50) => Ok(await service.ListarAsync(pagina, limite, ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> Obtener(Guid id, CancellationToken ct) => Ok(await service.ObtenerAsync(id, ct));
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPost] public async Task<IActionResult> Crear(PaqueteEntrada dto, CancellationToken ct)
    { var creado = await service.GuardarAsync(null, dto, ct); return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado); }
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpPut("{id:guid}")] public async Task<IActionResult> Actualizar(Guid id, PaqueteEntrada dto, CancellationToken ct) => Ok(await service.GuardarAsync(id, dto, ct));
    [Authorize(Roles = "Administrador,Supervisor")]
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    { await service.EliminarAsync(id, ct); return NoContent(); }
}
