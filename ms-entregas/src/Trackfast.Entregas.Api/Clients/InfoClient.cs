using System.Net;
using System.Net.Http.Json;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using ec.edu.espe.trackfast.Exceptions;

namespace ec.edu.espe.trackfast.Clients;

public interface IInfoClient
{
    Task<ClienteResumenDto?> ObtenerClienteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PaqueteResumenDto?> ObtenerPaqueteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<RepartidorResumenDto?> ObtenerRepartidorAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class InfoClient(HttpClient http) : IInfoClient
{
    public Task<ClienteResumenDto?> ObtenerClienteAsync(
        Guid id, CancellationToken cancellationToken = default) =>
        ObtenerAsync<ClienteResumenDto>($"api/informacion/clientes/{id}", cancellationToken);

    public Task<PaqueteResumenDto?> ObtenerPaqueteAsync(
        Guid id, CancellationToken cancellationToken = default) =>
        ObtenerAsync<PaqueteResumenDto>($"api/informacion/paquetes/{id}", cancellationToken);

    public Task<RepartidorResumenDto?> ObtenerRepartidorAsync(
        Guid id, CancellationToken cancellationToken = default) =>
        ObtenerAsync<RepartidorResumenDto>($"api/informacion/repartidores/{id}", cancellationToken);

    private async Task<T?> ObtenerAsync<T>(string ruta, CancellationToken cancellationToken)
        where T : class
    {
        using var response = await http.GetAsync(ruta, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new ServicioExternoNoDisponibleException("ms-info no está disponible.");
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
    }
}
