using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Utils.Mapping;

namespace ec.edu.espe.trackfast.Services;

public sealed class RecorridoService(IRecorridoRepository repository, ec.edu.espe.trackfast.Clients.IInfoClient info, IActorEntrega actor) : IRecorridoService
{
    public async Task<RecorridoDto> CrearAsync(
        CrearRecorridoDto dto, CancellationToken cancellationToken = default)
    {
        if (!actor.EsAdministrador) throw new PermisoDenegadoException();
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos del recorrido son obligatorios.");
        }

        var repartidor = await info.ObtenerRepartidorAsync(dto.IdRepartidorRef, cancellationToken)
            ?? throw new ReferenciaNoEncontradaException("repartidor");
        if (!repartidor.Disponible) throw new ReglaNegocioException("El repartidor no está disponible.");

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
        if (!actor.EsAdministrador)
        {
            if (string.IsNullOrEmpty(actor.CodigoEmpleado)) throw new PermisoDenegadoException();
            var propio = await info.ObtenerRepartidorPorCodigoAsync(actor.CodigoEmpleado, cancellationToken) ?? throw new PermisoDenegadoException();
            if (idRepartidor.HasValue && idRepartidor.Value != propio.Id) throw new PermisoDenegadoException();
            idRepartidor = propio.Id;
        }
        var recorridos = await repository.ObtenerAsync(idRepartidor, fecha, cancellationToken);
        return recorridos.Select(recorrido => recorrido.ToDto()).ToArray();
    }

    public async Task EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!actor.EsAdministrador) throw new PermisoDenegadoException();
        var recorrido = await ObtenerEntidadAsync(id, cancellationToken);
        if (recorrido.Entregas.Count != 0) throw new ReglaNegocioException("No se puede eliminar un recorrido que tiene entregas o historial.");
        await repository.EliminarAsync(recorrido, cancellationToken);
        await repository.GuardarAsync(cancellationToken);
    }

    private async Task<Recorrido> ObtenerEntidadAsync(Guid id, CancellationToken cancellationToken)
    {
        var recorrido = await repository.ObtenerPorIdAsync(id, cancellationToken) ?? throw new RecorridoNoEncontradoException(id);
        if (!actor.EsAdministrador)
        {
            if (string.IsNullOrEmpty(actor.CodigoEmpleado)) throw new PermisoDenegadoException();
            var propio = await info.ObtenerRepartidorPorCodigoAsync(actor.CodigoEmpleado, cancellationToken) ?? throw new PermisoDenegadoException();
            if (recorrido.IdRepartidorRef != propio.Id) throw new PermisoDenegadoException();
        }
        return recorrido;
    }
}
