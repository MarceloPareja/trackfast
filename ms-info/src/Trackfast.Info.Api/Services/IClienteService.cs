using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;

namespace ec.edu.espe.trackfast.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<ClienteDto> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ClienteDto> ObtenerPorCedulaAsync(string cedula, CancellationToken cancellationToken = default);
    Task<ClienteCreadoDto> CrearAsync(CrearClienteDto dto, CancellationToken cancellationToken = default);
    Task<ClienteDto> ActualizarAsync(Guid id, ActualizarClienteDto dto, CancellationToken cancellationToken = default);
    Task EliminarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ResultadoVerificacionDto> VerificarCodigoAsync(Guid id, VerificarCodigoDto dto, CancellationToken cancellationToken = default);
}
