using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;

namespace ec.edu.espe.trackfast.Services;

public interface IEntregaService
{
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
