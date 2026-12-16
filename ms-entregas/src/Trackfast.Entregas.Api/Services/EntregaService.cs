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
    IInfoClient infoClient,
    IActorEntrega actor) : IEntregaService
{
    private const string AlfabetoCodigo = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<SeguimientoEntregaDto> RastrearAsync(string codigo, CancellationToken cancellationToken = default)
    {
        if (codigo.Length != 64 || !codigo.All(char.IsAsciiHexDigit)) throw new ReferenciaNoEncontradaException("rastreo");
        var entrega = await repository.ObtenerPorRastreoAsync(codigo, cancellationToken)
            ?? throw new ReferenciaNoEncontradaException("rastreo");
        var activa = entrega.Estado is EstadosEntrega.EnProgreso or EstadosEntrega.Retrasada;
        return new SeguimientoEntregaDto
        {
            IdEntrega = entrega.Id, IdRecorrido = entrega.IdRecorrido, Estado = entrega.Estado, Inicio = entrega.Inicio,
            EsSuTurno = activa,
            PendientesDelante = activa ? 0 : entrega.Estado == EstadosEntrega.Asignada ? await repository.PendientesAntesAsync(entrega, cancellationToken) : null,
            Incidencias = entrega.Incidencias.OrderByDescending(x => x.Reportada).Select(x => new IncidenciaPublicaDto { Tipo = x.Tipo, Reportada = x.Reportada }).ToArray()
        };
    }

    public async Task<IReadOnlyList<EntregaDto>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken cancellationToken = default)
    {
        if (!actor.EsAdministrador)
        {
            var propio = await ObtenerRepartidorActualAsync(cancellationToken);
            if (repartidor.HasValue && repartidor.Value != propio.Id) throw new PermisoDenegadoException();
            repartidor = propio.Id;
        }
        if (pagina < 1 || limite is < 1 or > 200) throw new SolicitudInvalidaException("Paginación inválida; máximo 200 registros.");
        var normalizado = estado is null ? null : EstadoEntregaValidator.Normalizar(estado)
            ?? throw new SolicitudInvalidaException("Estado desconocido.");
        return (await repository.ListarAsync(repartidor, normalizado, pagina, limite, cancellationToken)).Select(x => x.ToDto()).ToArray();
    }

    public Task<ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken cancellationToken = default)
    {
        if (!actor.EsAdministrador) throw new PermisoDenegadoException();
        return repository.ResumenAsync(repartidor, cancellationToken);
    }

    public async Task<EntregaDto> CrearAsync(
        CrearEntregaDto dto, CancellationToken cancellationToken = default)
    {
        if (!actor.EsAdministrador) throw new PermisoDenegadoException();
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos de la entrega son obligatorios.");
        }

        var recorrido = await recorridos.ObtenerPorIdAsync(dto.IdRecorrido, cancellationToken)
            ?? throw new RecorridoNoEncontradoException(dto.IdRecorrido);

        var paquete = await infoClient.ObtenerPaqueteAsync(dto.IdPaqueteRef, cancellationToken)
            ?? throw new ReferenciaNoEncontradaException("paquete");
        var repartidor = await infoClient.ObtenerRepartidorAsync(recorrido.IdRepartidorRef, cancellationToken)
            ?? throw new ReferenciaNoEncontradaException("repartidor");
        if (!repartidor.Disponible) throw new ReglaNegocioException("El repartidor no está disponible.");
        if (dto.IdClienteRef.HasValue && dto.IdClienteRef.Value != paquete.IdClienteRef)
            throw new SolicitudInvalidaException("El cliente no coincide con el destinatario del paquete.");
        if (await infoClient.ObtenerClienteAsync(paquete.IdClienteRef, cancellationToken) is null)
            throw new ReferenciaNoEncontradaException("cliente");

        return await repository.ConBloqueoAsignacionAsync(recorrido.IdRepartidorRef, async () =>
        {
        if (await repository.ContarActivasAsync(recorrido.IdRepartidorRef, cancellationToken) >= repartidor.CapacidadMaxima)
            throw new ReglaNegocioException("El repartidor alcanzó su capacidad máxima.");
        if (await repository.PaqueteAsignadoAsync(dto.IdPaqueteRef, cancellationToken))
            throw new ReglaNegocioException("El paquete ya está asignado a una entrega activa.");

        var ahora = DateTime.UtcNow;
        var entrega = new Entrega
        {
            Id = Guid.NewGuid(),
            IdRecorrido = dto.IdRecorrido,
            IdPaqueteRef = dto.IdPaqueteRef,
            IdClienteRef = paquete.IdClienteRef,
            Estado = EstadosEntrega.Asignada,
            Asignada = ahora,
            CodigoConfirmacion = GenerarCodigo(),
            CodigoRastreo = Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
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
        }, cancellationToken);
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
        if (paquete is not null) paquete.Estado = EstadoEntregaValidator.MapearEstadoPaquete(entrega.Estado);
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
        if (nuevo == EstadosEntrega.Completada)
            throw new SolicitudInvalidaException("Use la confirmación con el código QR del cliente para completar la entrega.");

        var entrega = await ObtenerEntidadAsync(id, cancellationToken);
        if (!EstadoEntregaValidator.EsTransicionValida(entrega.Estado, nuevo))
        {
            throw new EstadoEntregaInvalidoException(
                $"No se puede pasar de '{entrega.Estado}' a '{nuevo}'.");
        }

        return await repository.ConBloqueoAsignacionAsync(entrega.Recorrido!.IdRepartidorRef, async () =>
        {
            if (nuevo is EstadosEntrega.EnProgreso or EstadosEntrega.Retrasada)
            {
                foreach (var estadoActivo in new[] { EstadosEntrega.EnProgreso, EstadosEntrega.Retrasada })
                {
                    var activas = await repository.ListarAsync(entrega.Recorrido.IdRepartidorRef, estadoActivo, 1, 200, cancellationToken);
                    if (activas.Any(x => x.Id != entrega.Id))
                        throw new ReglaNegocioException("El repartidor ya se dirige a otro cliente. Finalice esa entrega antes de iniciar otra.");
                }
            }
            var cambioPaquete = AplicarEstado(entrega, nuevo, DateTime.UtcNow);
            if (cambioPaquete is not null) await repository.AgregarEstadoPaqueteAsync(cambioPaquete, cancellationToken);
            await repository.GuardarAsync(cancellationToken);
            return entrega.ToDto();
        }, cancellationToken);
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
        if (dto is null || string.IsNullOrWhiteSpace(dto.Codigo) || dto.Codigo.Trim().Length != 12)
        {
            throw new SolicitudInvalidaException("El código de confirmación es obligatorio.");
        }

        var entrega = await ObtenerEntidadAsync(id, cancellationToken);
        if (entrega.Estado is not (EstadosEntrega.EnProgreso or EstadosEntrega.Retrasada))
        {
            throw new EstadoEntregaInvalidoException(
                "Solo se puede confirmar una entrega en progreso o retrasada.");
        }

        if (entrega.IdClienteRef is not Guid cliente
            || !await infoClient.VerificarCodigoClienteAsync(cliente, dto.Codigo.Trim(), cancellationToken))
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

    private async Task<Entrega> ObtenerEntidadAsync(Guid id, CancellationToken cancellationToken)
    {
        var entrega = await repository.ObtenerPorIdAsync(id, cancellationToken) ?? throw new EntregaNoEncontradaException(id);
        if (!actor.EsAdministrador)
        {
            var repartidor = await ObtenerRepartidorActualAsync(cancellationToken);
            if (entrega.Recorrido?.IdRepartidorRef != repartidor.Id) throw new PermisoDenegadoException();
        }
        return entrega;
    }

    private async Task<ec.edu.espe.trackfast.DTOs.Integracion.Info.RepartidorResumenDto> ObtenerRepartidorActualAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(actor.CodigoEmpleado)) throw new PermisoDenegadoException();
        return await infoClient.ObtenerRepartidorPorCodigoAsync(actor.CodigoEmpleado, ct) ?? throw new PermisoDenegadoException();
    }

    private static string GenerarCodigo() =>
        string.Create(12, 0, (destino, _) =>
        {
            for (var i = 0; i < destino.Length; i++)
            {
                destino[i] = AlfabetoCodigo[RandomNumberGenerator.GetInt32(AlfabetoCodigo.Length)];
            }
        });
}
