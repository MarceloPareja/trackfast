using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.espe.trackfast.Mapa;

[ApiController]
[Route("api/mapa")]
public sealed class MapaController(SeguimientoService service) : ControllerBase
{
    [HttpPost("rutas")]
    [Authorize(Roles = "Administrador,Supervisor,Repartidor")]
    public async Task<IActionResult> Ruta(SolicitudRuta dto, [FromServices] IRutaService rutas, CancellationToken ct) =>
        Ok(await rutas.CalcularAsync(dto, ct));

    [HttpPost("entregas/{id:guid}/ubicaciones")]
    [Authorize(Roles = "Repartidor")]
    public async Task<IActionResult> Registrar(Guid id, RegistrarUbicacion dto, CancellationToken ct) =>
        StatusCode(201, await service.RegistrarAsync(id, User.FindFirst("codigoEmpleado")?.Value ?? "", dto, ct));

    [HttpGet("entregas/{id:guid}/traza")]
    [Authorize(Roles = "Administrador,Supervisor")]
    public async Task<IActionResult> Historial(Guid id, DateTime? desde, CancellationToken ct, int limite = 500)
    {
        var puntos = await service.HistorialAsync(id, desde, limite, ct);
        return Ok(new { ubicaciones = puntos,
            geometriaCalculada = puntos.Count < 2 ? null : new { type = "LineString", coordinates = puntos.Select(x => x.Punto.Coordinates) } });
    }

    [HttpGet("seguimiento/{codigo}")]
    [AllowAnonymous]
    public async Task<IActionResult> Seguir(string codigo, CancellationToken ct)
    {
        var punto = await service.PublicoAsync(codigo, ct);
        Response.Headers.CacheControl = "no-store";
        return Ok(punto);
    }
}
