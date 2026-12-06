using System.Security.Cryptography;
using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Utils.Mapping;

namespace ec.edu.espe.trackfast.Services;

public sealed class EntregaService(
    IEntregaRepository repository,
    IRecorridoRepository recorridos,
    IInfoClient infoClient) : IEntregaService
{
    private const string AlfabetoCodigo = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<EntregaDto> CrearAsync(
        CrearEntregaDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos de la entrega son obligatorios.");
        }

        _ = await recorridos.ObtenerPorIdAsync(dto.IdRecorrido, cancellationToken)
            ?? throw new RecorridoNoEncontradoException(dto.IdRecorrido);

        var ahora = DateTime.UtcNow;
        var entrega = new Entrega
        {
            Id = Guid.NewGuid(),
            IdRecorrido = dto.IdRecorrido,
            IdPaqueteRef = dto.IdPaqueteRef,
            IdClienteRef = dto.IdClienteRef,
            Estado = EstadosEntrega.Asignada,
            Asignada = ahora,
            CodigoConfirmacion = GenerarCodigo()
        };

        entrega.Estados.Add(new EstadoEntrega
        {
            Id = Guid.NewGuid(),
            IdEntrega = entrega.Id,
            EstadoAnterior = EstadosEntrega.Asignada,
            EstadoNuevo = EstadosEntrega.Asignada,
            Ocurrido = ahora
        });

        await repository.AgregarAsync(entrega, cancellationToken);
        await repository.AgregarEstadoPaqueteAsync(CrearEstadoPaquete(
            entrega, "Pendiente", "Pendiente", ahora), cancellationToken);
        await repository.GuardarAsync(cancellationToken);
        return entrega.ToDto();
    }

    public async Task<EntregaDto> ObtenerAsync(
        Guid id, CancellationToken cancellationToken = default) =>
        (await ObtenerEntidadAsync(id, cancellationToken)).ToDto();

    public async Task<ContextoEntregaDto> ObtenerContextoAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var entrega = await ObtenerEntidadAsync(id, cancellationToken);

        var cliente = entrega.IdClienteRef is Guid idCliente
            ? await infoClient.ObtenerClienteAsync(idCliente, cancellationToken)
            : null;
        var paquete = await infoClient.ObtenerPaqueteAsync(entrega.IdPaqueteRef, cancellationToken);
        var repartidor = entrega.Recorrido is null
            ? null
            : await infoClient.ObtenerRepartidorAsync(entrega.Recorrido.IdRepartidorRef, cancellationToken);

        return new ContextoEntregaDto
        {
            Entrega = entrega.ToDto(),
            Cliente = cliente,
            Paquete = paquete,
            Repartidor = repartidor
        };
    }

    public async Task<EntregaDto> CambiarEstadoAsync(
        Guid id, CambiarEstadoEntregaDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Estado))
        {
            throw new SolicitudInvalidaException("El estado es obligatorio.");
        }

        var nuevo = EstadoEntregaValidator.Normalizar(dto.Estado)
            ?? throw new SolicitudInvalidaException(
                $"Estado desconocido. Valores permitidos: {string.Join(", ", EstadosEntrega.Todos)}.");

        var entrega = await ObtenerEntidadAsync(id, cancellationToken);
        if (!EstadoEntregaValidator.EsTransicionValida(entrega.Estado, nuevo))
        {
            throw new EstadoEntregaInvalidoException(
                $"No se puede pasar de '{entrega.Estado}' a '{nuevo}'.");
        }

        var cambioPaquete = AplicarEstado(entrega, nuevo, DateTime.UtcNow);
        if (cambioPaquete is not null)
        {
            await repository.AgregarEstadoPaqueteAsync(cambioPaquete, cancellationToken);
        }

        await repository.GuardarAsync(cancellationToken);
        return entrega.ToDto();
    }

    public async Task<IncidenciaDto> ReportarIncidenciaAsync(
        Guid id, CrearIncidenciaDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Tipo))
        {
            throw new SolicitudInvalidaException("El tipo de incidencia es obligatorio.");
        }

        var entrega = await ObtenerEntidadAsync(id, cancellationToken);
        if (entrega.Estado is EstadosEntrega.Completada or EstadosEntrega.Cancelada)
        {
            throw new EstadoEntregaInvalidoException(
                "No se pueden reportar incidencias sobre una entrega finalizada.");
        }

        var ahora = DateTime.UtcNow;
        var incidencia = new Incidencia
        {
            Id = Guid.NewGuid(),
            IdEntrega = id,
            Tipo = dto.Tipo.Trim(),
            Observaciones = dto.Observaciones?.Trim(),
            Reportada = ahora
        };
        entrega.Incidencias.Add(incidencia);

        if (entrega.Estado == EstadosEntrega.EnProgreso)
        {
            var cambioPaquete = AplicarEstado(entrega, EstadosEntrega.Retrasada, ahora);
            if (cambioPaquete is not null)
            {
                await repository.AgregarEstadoPaqueteAsync(cambioPaquete, cancellationToken);
            }
        }

        await repository.GuardarAsync(cancellationToken);
        return incidencia.ToDto();
    }

    public async Task<EntregaDto> ConfirmarAsync(
        Guid id, ConfirmarEntregaDto dto, CancellationToken cancellationToken = default)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Codigo))
        {
            throw new SolicitudInvalidaException("El código de confirmación es obligatorio.");
        }

        var entrega = await ObtenerEntidadAsync(id, cancellationToken);
        if (entrega.Estado is not (EstadosEntrega.EnProgreso or EstadosEntrega.Retrasada))
        {
            throw new EstadoEntregaInvalidoException(
                "Solo se puede confirmar una entrega en progreso o retrasada.");
        }

        if (!string.Equals(entrega.CodigoConfirmacion, dto.Codigo.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new CodigoConfirmacionInvalidoException();
        }

        var cambioPaquete = AplicarEstado(entrega, EstadosEntrega.Completada, DateTime.UtcNow);
        if (cambioPaquete is not null)
        {
            await repository.AgregarEstadoPaqueteAsync(cambioPaquete, cancellationToken);
        }

        await repository.GuardarAsync(cancellationToken);
        return entrega.ToDto();
    }

    /// <summary>
    /// Aplica la transición de la entrega y devuelve el registro de estado del
    /// paquete cuando el mapeo cambia. El llamador decide si lo persiste.
    /// </summary>
    private static EstadoPaquete? AplicarEstado(Entrega entrega, string nuevo, DateTime ocurrido)
    {
        var anterior = entrega.Estado;
        entrega.Estado = nuevo;

        if (nuevo == EstadosEntrega.EnProgreso && entrega.Inicio is null)
        {
            entrega.Inicio = ocurrido;
        }

        if (nuevo is EstadosEntrega.Completada or EstadosEntrega.Cancelada)
        {
            entrega.Fin = ocurrido;
        }

        entrega.Estados.Add(new EstadoEntrega
        {
            Id = Guid.NewGuid(),
            IdEntrega = entrega.Id,
            EstadoAnterior = anterior,
            EstadoNuevo = nuevo,
            Ocurrido = ocurrido
        });

        var estadoAnteriorPaquete = EstadoEntregaValidator.MapearEstadoPaquete(anterior);
        var estadoNuevoPaquete = EstadoEntregaValidator.MapearEstadoPaquete(nuevo);
        if (string.Equals(estadoAnteriorPaquete, estadoNuevoPaquete, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return CrearEstadoPaquete(entrega, estadoAnteriorPaquete, estadoNuevoPaquete, ocurrido);
    }

    private static EstadoPaquete CrearEstadoPaquete(
        Entrega entrega, string anterior, string nuevo, DateTime ocurrido) => new()
    {
        Id = Guid.NewGuid(),
        IdPaqueteRef = entrega.IdPaqueteRef,
        IdEntregaRef = entrega.Id,
        EstadoAnterior = anterior,
        EstadoNuevo = nuevo,
        Ocurrido = ocurrido
    };

    private async Task<Entrega> ObtenerEntidadAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.ObtenerPorIdAsync(id, cancellationToken)
        ?? throw new EntregaNoEncontradaException(id);

    private static string GenerarCodigo() =>
        string.Create(12, 0, (destino, _) =>
        {
            for (var i = 0; i < destino.Length; i++)
            {
                destino[i] = AlfabetoCodigo[RandomNumberGenerator.GetInt32(AlfabetoCodigo.Length)];
            }
        });
}
