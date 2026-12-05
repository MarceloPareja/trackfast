using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;

namespace ec.edu.espe.trackfast.Services;

public interface IRecorridoService
{
    Task<RecorridoDto> CrearAsync(CrearRecorridoDto dto, CancellationToken cancellationToken = default);

    Task<RecorridoDto> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RecorridoDto>> ObtenerAsync(
        Guid? idRepartidor, DateOnly? fecha, CancellationToken cancellationToken = default);

    Task EliminarAsync(Guid id, CancellationToken cancellationToken = default);
}
