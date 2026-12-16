using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.DTOs;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ec.edu.espe.trackfast.Services;

public sealed class DatoMaestroNoEncontradoException(string nombre) : TrackfastException(
    $"No se encontró {nombre}.", 404, "Registro no encontrado", "registro.no_encontrado");

public static class ValidacionMaestros
{
    public static void Entrada(object dto)
    {
        try { Validator.ValidateObject(dto, new ValidationContext(dto), true); }
        catch (ValidationException error) { throw new SolicitudInvalidaException(error.Message); }
    }
    public static void Pagina(int pagina, int limite)
    { if (pagina < 1 || limite is < 1 or > 200) throw new SolicitudInvalidaException("Paginación inválida; límite máximo 200."); }
    public static async Task Guardar(Func<Task> guardar)
    {
        try { await guardar(); }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: "23505" or "23503" })
        { throw new ReglaNegocioException("El registro está duplicado o tiene referencias incompatibles."); }
    }
    public static string Celular(string value) => value.Trim().StartsWith("+593", StringComparison.Ordinal) ? "0" + value.Trim()[4..] : value.Trim();
}

public sealed class RepartidorService(IDatosMaestrosRepository<Repartidor> repository)
{
    public async Task<IReadOnlyList<RepartidorSalida>> ListarAsync(int pagina, int limite, CancellationToken ct)
    { ValidacionMaestros.Pagina(pagina, limite); return (await repository.ListarAsync(pagina, limite, ct)).Select(Salida).ToArray(); }
    public async Task<RepartidorSalida> ObtenerAsync(Guid id, CancellationToken ct) => Salida(await Buscar(id, ct));
    public async Task<RepartidorSalida> PorCodigoAsync(string codigo, CancellationToken ct) => Salida(
        await repository.BuscarAsync(x => x.CodigoEmpleado == codigo.Trim(), ct) ?? throw new DatoMaestroNoEncontradoException("repartidor"));
    public async Task<RepartidorSalida> GuardarAsync(Guid? id, RepartidorEntrada dto, CancellationToken ct)
    {
        ValidacionMaestros.Entrada(dto);
        var actual = id.HasValue ? await Buscar(id.Value, ct) : new Repartidor { Id = Guid.NewGuid() };
        var celular = ValidacionMaestros.Celular(dto.Celular);
        var internacional = "+593" + celular[1..];
        var cedula = dto.Cedula.Trim(); var codigo = dto.CodigoEmpleado.Trim(); var correo = dto.Correo.Trim().ToLowerInvariant();
        if (await repository.ExisteAsync(x => x.Id != actual.Id && (x.Cedula == cedula || x.CodigoEmpleado == codigo
            || x.Celular == celular || x.Celular == internacional || x.Correo == correo), ct))
            throw new ReglaNegocioException("Cédula, celular, correo o código de empleado duplicado.");
        actual.Cedula = cedula; actual.Nombres = dto.Nombres.Trim(); actual.Apellidos = dto.Apellidos.Trim();
        actual.Correo = correo; actual.Celular = celular; actual.CodigoEmpleado = codigo;
        actual.CapacidadMaxima = dto.CapacidadMaxima; actual.Disponible = dto.Disponible;
        if (!id.HasValue) repository.Agregar(actual);
        await ValidacionMaestros.Guardar(() => repository.GuardarAsync(ct));
        return Salida(actual);
    }
    public async Task EliminarAsync(Guid id, CancellationToken ct)
    { repository.Eliminar(await Buscar(id, ct)); await ValidacionMaestros.Guardar(() => repository.GuardarAsync(ct)); }
    private async Task<Repartidor> Buscar(Guid id, CancellationToken ct) =>
        await repository.BuscarAsync(x => x.Id == id, ct) ?? throw new DatoMaestroNoEncontradoException("repartidor");
    private static RepartidorSalida Salida(Repartidor x) => new()
    { Id = x.Id, Cedula = x.Cedula, Nombres = x.Nombres, Apellidos = x.Apellidos, Correo = x.Correo, Celular = x.Celular,
        CodigoEmpleado = x.CodigoEmpleado, CapacidadMaxima = x.CapacidadMaxima, Disponible = x.Disponible };
}

public sealed class PaqueteService(IDatosMaestrosRepository<Paquete> repository, IClienteRepository clientes)
{
    public async Task<IReadOnlyList<PaqueteSalida>> ListarAsync(int pagina, int limite, CancellationToken ct)
    { ValidacionMaestros.Pagina(pagina, limite); return (await repository.ListarAsync(pagina, limite, ct)).Select(Salida).ToArray(); }
    public async Task<PaqueteSalida> ObtenerAsync(Guid id, CancellationToken ct) => Salida(await Buscar(id, ct));
    public async Task<PaqueteSalida> GuardarAsync(Guid? id, PaqueteEntrada dto, CancellationToken ct)
    {
        ValidacionMaestros.Entrada(dto);
        if (dto.IdClienteRef == Guid.Empty) throw new SolicitudInvalidaException("El cliente es obligatorio.");
        if (await clientes.ObtenerPorIdAsync(dto.IdClienteRef, ct) is null) throw new DatoMaestroNoEncontradoException("cliente");
        var actual = id.HasValue ? await Buscar(id.Value, ct) : new Paquete { Id = Guid.NewGuid(), CodGuia = Guid.NewGuid().ToString("N") };
        actual.IdClienteRef = dto.IdClienteRef; actual.Descripcion = dto.Descripcion.Trim(); actual.Detalle = dto.Detalle.Trim();
        actual.InstruccionesManejo = dto.InstruccionesManejo?.Trim();
        if (!id.HasValue) repository.Agregar(actual);
        await ValidacionMaestros.Guardar(() => repository.GuardarAsync(ct));
        return Salida(actual);
    }
    public async Task EliminarAsync(Guid id, CancellationToken ct)
    { repository.Eliminar(await Buscar(id, ct)); await ValidacionMaestros.Guardar(() => repository.GuardarAsync(ct)); }
    private async Task<Paquete> Buscar(Guid id, CancellationToken ct) =>
        await repository.BuscarAsync(x => x.Id == id, ct) ?? throw new DatoMaestroNoEncontradoException("paquete");
    private static PaqueteSalida Salida(Paquete x) => new()
    { Id = x.Id, IdClienteRef = x.IdClienteRef, Descripcion = x.Descripcion, Detalle = x.Detalle,
        InstruccionesManejo = x.InstruccionesManejo, CodGuia = x.CodGuia };
}
