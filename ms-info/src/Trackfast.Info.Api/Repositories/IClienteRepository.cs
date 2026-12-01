using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Repositories;

/// <summary>
/// Operaciones de persistencia de clientes, alineadas con los endpoints de
/// gestión de clientes y verificación de identidad (CU03 y CU15).
/// </summary>
public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(CancellationToken cancellationToken = default);

    Task<Cliente?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Cliente?> ObtenerPorCedulaAsync(string cedula, CancellationToken cancellationToken = default);

    Task<bool> ExisteCedulaAsync(string cedula, Guid? exceptoId = null, CancellationToken cancellationToken = default);

    Task<bool> ExisteCelularAsync(string celular, Guid? exceptoId = null, CancellationToken cancellationToken = default);

    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<Cliente> AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default);

    Task<Cliente?> ActualizarAsync(Guid id, Action<Cliente> aplicarCambios, CancellationToken cancellationToken = default);

    Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> VerificarCodigoAsync(Guid id, string codigo, CancellationToken cancellationToken = default);
}
