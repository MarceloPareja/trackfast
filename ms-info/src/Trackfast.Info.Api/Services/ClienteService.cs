using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Utils.Mapping;
using ec.edu.espe.trackfast.Utils.Validation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ec.edu.espe.trackfast.Services;

public sealed class ClienteService(IClienteRepository repository) : IClienteService
{
    private const int MaxIntentosCodigo = 10;
    private const int LongitudCodigo = 12;
    private const string AlfabetoCodigo = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<IReadOnlyList<ClienteDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await repository.ObtenerTodosAsync(cancellationToken);
        return clientes.Select(cliente => cliente.ToDto()).ToArray();
    }

    public async Task<ClienteDto> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        (await ObtenerEntidadAsync(id, cancellationToken)).ToDto();

    public async Task<ClienteDto> ObtenerPorCedulaAsync(string cedula, CancellationToken cancellationToken = default)
    {
        if (!CedulaEcuatorianaAttribute.EsCedulaValida(cedula))
        {
            throw new SolicitudInvalidaException("La cédula no es una cédula ecuatoriana válida.");
        }

        var cliente = await repository.ObtenerPorCedulaAsync(cedula.Trim(), cancellationToken)
            ?? throw new ClienteNoEncontradoException("No existe un cliente registrado con esa cédula.");

        return cliente.ToDto();
    }

    public async Task<ClienteCreadoDto> CrearAsync(CrearClienteDto dto, CancellationToken cancellationToken = default)
    {
        ValidarEntrada(dto);
        var cliente = dto.ToEntity();
        cliente.Id = Guid.NewGuid();
        cliente.Celular = NormalizarCelular(cliente.Celular);
        cliente.CodIdentificacion = GenerarCodigoIdentificacion();
        ValidarEntrada(cliente);

        await ValidarUnicidadAsync(cliente.Cedula, cliente.Celular, null, cancellationToken);
        await AsegurarCodigoUnicoAsync(cliente, cancellationToken);

        var creado = await EjecutarEscrituraAsync(() => repository.AgregarAsync(cliente, cancellationToken));
        return creado.ToCreadoDto();
    }

    public async Task<ClienteDto> ActualizarAsync(
        Guid id, ActualizarClienteDto dto, CancellationToken cancellationToken = default)
    {
        ValidarEntrada(dto);
        var propuesta = await ObtenerEntidadAsync(id, cancellationToken);
        propuesta.AplicarPatch(dto);
        propuesta.Celular = NormalizarCelular(propuesta.Celular);
        ValidarEntrada(propuesta);

        await ValidarUnicidadAsync(propuesta.Cedula, propuesta.Celular, id, cancellationToken);

        var actualizado = await EjecutarEscrituraAsync(() => repository.ActualizarAsync(id, cliente =>
        {
            cliente.AplicarPatch(dto);
            cliente.Celular = propuesta.Celular;
        }, cancellationToken));

        return (actualizado ?? throw NoEncontrado(id)).ToDto();
    }

    public async Task EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await EjecutarEscrituraAsync(() => repository.EliminarAsync(id, cancellationToken)))
        {
            throw NoEncontrado(id);
        }
    }

    public async Task<ResultadoVerificacionDto> VerificarCodigoAsync(
        Guid id, VerificarCodigoDto dto, CancellationToken cancellationToken = default)
    {
        ValidarEntrada(dto);
        await ObtenerEntidadAsync(id, cancellationToken);

        return new ResultadoVerificacionDto
        {
            Id = id,
            Valido = await repository.VerificarCodigoAsync(id, dto.Codigo, cancellationToken)
        };
    }

    private async Task<Cliente> ObtenerEntidadAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.ObtenerPorIdAsync(id, cancellationToken) ?? throw NoEncontrado(id);

    private async Task ValidarUnicidadAsync(
        string cedula, string celular, Guid? exceptoId, CancellationToken cancellationToken)
    {
        if (await repository.ExisteCedulaAsync(cedula, exceptoId, cancellationToken))
        {
            throw new CedulaDuplicadaException();
        }

        var celularLocal = NormalizarCelular(celular);
        var celularInternacional = "+593" + celularLocal[1..];
        if (await repository.ExisteCelularAsync(celularLocal, exceptoId, cancellationToken)
            || await repository.ExisteCelularAsync(celularInternacional, exceptoId, cancellationToken))
        {
            throw new CelularDuplicadoException();
        }
    }

    private async Task AsegurarCodigoUnicoAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        for (var intento = 0; intento < MaxIntentosCodigo; intento++)
        {
            if (!await repository.ExisteCodigoAsync(cliente.CodIdentificacion, cancellationToken))
            {
                return;
            }

            cliente.CodIdentificacion = GenerarCodigoIdentificacion();
        }

        throw new CodigoIdentificacionDuplicadoException();
    }

    // Cada escritura del repositorio confirma una sola unidad mediante SaveChangesAsync.
    // Los índices únicos siguen protegiendo los datos ante peticiones concurrentes.
    private static async Task<T> EjecutarEscrituraAsync<T>(Func<Task<T>> operacion)
    {
        try
        {
            return await operacion();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres)
        {
            throw ClasificarConflictoUnico(postgres, exception);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new ReglaNegocioException(
                "El cliente tiene registros relacionados que impiden esta operación.", exception);
        }
    }

    private static ReglaNegocioException ClasificarConflictoUnico(
        PostgresException postgres, Exception causa)
    {
        var referencia = $"{postgres.ConstraintName} {postgres.ColumnName}";

        if (referencia.Contains("cedula", StringComparison.OrdinalIgnoreCase))
        {
            return new CedulaDuplicadaException(causa);
        }

        if (referencia.Contains("celular", StringComparison.OrdinalIgnoreCase))
        {
            return new CelularDuplicadoException(causa);
        }

        if (referencia.Contains("cod_identificacion", StringComparison.OrdinalIgnoreCase)
            || referencia.Contains("codigo", StringComparison.OrdinalIgnoreCase))
        {
            return new CodigoIdentificacionDuplicadoException(causa);
        }

        return new ReglaNegocioException(
            "Ya existe un registro con los mismos datos únicos.", causa);
    }

    private static void ValidarEntrada(object dto)
    {
        if (dto is null)
        {
            throw new SolicitudInvalidaException("Los datos de la solicitud son obligatorios.");
        }

        try
        {
            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);
        }
        catch (ValidationException exception)
        {
            throw new SolicitudInvalidaException(exception.Message, exception);
        }
    }

    private static string GenerarCodigoIdentificacion() =>
        string.Create(LongitudCodigo, AlfabetoCodigo, (destino, alfabeto) =>
        {
            for (var i = 0; i < destino.Length; i++)
            {
                destino[i] = alfabeto[RandomNumberGenerator.GetInt32(alfabeto.Length)];
            }
        });

    private static string NormalizarCelular(string celular)
    {
        var normalizado = celular.Trim();
        return normalizado.StartsWith("+593", StringComparison.Ordinal)
            ? "0" + normalizado[4..]
            : normalizado;
    }

    private static ClienteNoEncontradoException NoEncontrado(Guid id) =>
        new($"No existe un cliente con id {id}.");
}
