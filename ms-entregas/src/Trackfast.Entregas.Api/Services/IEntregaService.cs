using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;

namespace ec.edu.espe.trackfast.Services;

public interface IEntregaService
{
    Task<SeguimientoEntregaDto> RastrearAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EntregaDto>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken cancellationToken = default);
    Task<ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken cancellationToken = default);
    Task<EntregaDto> CrearAsync(CrearEntregaDto dto, CancellationToken cancellationToken = default);

    Task<EntregaDto> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ContextoEntregaDto> ObtenerContextoAsync(Guid id, CancellationToken cancellationToken = default);

    Task<EntregaDto> CambiarEstadoAsync(
        Guid id, CambiarEstadoEntregaDto dto, CancellationToken cancellationToken = default);

    Task<IncidenciaDto> ReportarIncidenciaAsync(
        Guid id, CrearIncidenciaDto dto, CancellationToken cancellationToken = default);

    Task<EntregaDto> ConfirmarAsync(
        Guid id, ConfirmarEntregaDto dto, CancellationToken cancellationToken = default);
}
