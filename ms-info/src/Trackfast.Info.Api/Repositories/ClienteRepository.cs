using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Repositories;

/// <summary>
/// Implementación de <see cref="IClienteRepository"/> sobre EF Core.
/// Las lecturas no rastrean entidades y las escrituras confirman los cambios.
/// </summary>
public sealed class ClienteRepository : IClienteRepository
{
    private const int MaxIntentosCodigo = 10;

    private readonly TrackfastInfoDbContext _context;

    public ClienteRepository(TrackfastInfoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Apellidos)
            .ThenBy(c => c.Nombres)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Cliente?> ObtenerPorCedulaAsync(string cedula, CancellationToken cancellationToken = default)
    {
        var cedulaNormalizada = cedula?.Trim() ?? string.Empty;

        return await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Cedula == cedulaNormalizada, cancellationToken);
    }

    public async Task<bool> ExisteCedulaAsync(
        string cedula,
        Guid? exceptoId = null,
        CancellationToken cancellationToken = default)
    {
        var cedulaNormalizada = cedula?.Trim() ?? string.Empty;

        return await _context.Clientes.AnyAsync(
            c => c.Cedula == cedulaNormalizada && (!exceptoId.HasValue || c.Id != exceptoId.Value),
            cancellationToken);
    }

    public async Task<bool> ExisteCelularAsync(
        string celular,
        Guid? exceptoId = null,
        CancellationToken cancellationToken = default)
    {
        var celularNormalizado = celular?.Trim() ?? string.Empty;

        return await _context.Clientes.AnyAsync(
            c => c.Celular == celularNormalizado && (!exceptoId.HasValue || c.Id != exceptoId.Value),
            cancellationToken);
    }

    public async Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var codigoNormalizado = codigo?.Trim() ?? string.Empty;

        return await _context.Clientes.AnyAsync(
            c => c.CodIdentificacion == codigoNormalizado,
            cancellationToken);
    }

    public async Task<Cliente> AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        if (await ExisteCedulaAsync(cliente.Cedula, null, cancellationToken))
        {
            throw new ValidationException("Ya existe un cliente registrado con esa cédula.");
        }

        if (await ExisteCelularAsync(cliente.Celular, null, cancellationToken))
        {
            throw new ValidationException("Ya existe un cliente registrado con ese celular.");
        }

        var intentos = 0;
        while (await ExisteCodigoAsync(cliente.CodIdentificacion, cancellationToken))
        {
            if (++intentos >= MaxIntentosCodigo)
            {
                throw new InvalidOperationException(
                    "No fue posible generar un código de identificación único para el cliente.");
            }

            cliente.CodIdentificacion = Cliente.GenerarCodigoIdentificacion();
        }

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync(cancellationToken);
        return cliente;
    }

    public async Task<Cliente?> ActualizarAsync(
        Guid id,
        Action<Cliente> aplicarCambios,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aplicarCambios);

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (cliente is null)
        {
            return null;
        }

        aplicarCambios(cliente);

        if (await ExisteCedulaAsync(cliente.Cedula, id, cancellationToken))
        {
            throw new ValidationException("Ya existe un cliente registrado con esa cédula.");
        }

        if (await ExisteCelularAsync(cliente.Celular, id, cancellationToken))
        {
            throw new ValidationException("Ya existe un cliente registrado con ese celular.");
        }

        await _context.SaveChangesAsync(cancellationToken);
        return cliente;
    }

    public async Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (cliente is null)
        {
            return false;
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> VerificarCodigoAsync(
        Guid id,
        string codigo,
        CancellationToken cancellationToken = default)
    {
        var codigoAlmacenado = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => c.CodIdentificacion)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrEmpty(codigoAlmacenado))
        {
            return false;
        }

        return CompararEnTiempoConstante(codigoAlmacenado, codigo?.Trim() ?? string.Empty);
    }

    private static bool CompararEnTiempoConstante(string esperado, string recibido)
    {
        var bytesEsperado = Encoding.UTF8.GetBytes(esperado);
        var bytesRecibido = Encoding.UTF8.GetBytes(recibido);

        return bytesEsperado.Length == bytesRecibido.Length &&
               CryptographicOperations.FixedTimeEquals(bytesEsperado, bytesRecibido);
    }
}
