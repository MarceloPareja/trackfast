using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Utils.Mapping;

namespace ec.edu.espe.trackfast.Services;

public sealed class RecorridoService(IRecorridoRepository repository) : IRecorridoService
{
    public async Task<RecorridoDto> CrearAsync(
        CrearRecorridoDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos del recorrido son obligatorios.");
        }

        var recorrido = new Recorrido
        {
            Id = Guid.NewGuid(),
            IdRepartidorRef = dto.IdRepartidorRef,
            Fecha = dto.Fecha ?? DateOnly.FromDateTime(DateTime.UtcNow),
            Observaciones = dto.Observaciones?.Trim(),
            Creado = DateTime.UtcNow
        };

        await repository.AgregarAsync(recorrido, cancellationToken);
        await repository.GuardarAsync(cancellationToken);
        return recorrido.ToDto();
    }

    public async Task<RecorridoDto> ObtenerAsync(
        Guid id, CancellationToken cancellationToken = default) =>
        (await ObtenerEntidadAsync(id, cancellationToken)).ToDto();

    public async Task<IReadOnlyList<RecorridoDto>> ObtenerAsync(
        Guid? idRepartidor, DateOnly? fecha, CancellationToken cancellationToken = default)
    {
        var recorridos = await repository.ObtenerAsync(idRepartidor, fecha, cancellationToken);
        return recorridos.Select(recorrido => recorrido.ToDto()).ToArray();
    }

    public async Task EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recorrido = await ObtenerEntidadAsync(id, cancellationToken);
        await repository.EliminarAsync(recorrido, cancellationToken);
        await repository.GuardarAsync(cancellationToken);
    }

    private async Task<Recorrido> ObtenerEntidadAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.ObtenerPorIdAsync(id, cancellationToken)
        ?? throw new RecorridoNoEncontradoException(id);
}
