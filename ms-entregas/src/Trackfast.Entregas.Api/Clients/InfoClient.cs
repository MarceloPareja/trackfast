using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using ec.edu.espe.trackfast.Exceptions;

namespace ec.edu.espe.trackfast.Clients;

public interface IInfoClient
{
    Task<bool> VerificarCodigoClienteAsync(Guid cliente, string codigo, CancellationToken cancellationToken = default);
    Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<ClienteResumenDto?> ObtenerClienteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PaqueteResumenDto?> ObtenerPaqueteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<RepartidorResumenDto?> ObtenerRepartidorAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class InfoClient(HttpClient http) : IInfoClient
{
    public async Task<bool> VerificarCodigoClienteAsync(Guid cliente, string codigo, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"api/informacion/clientes/{cliente}/verificar")
        { Content = JsonContent.Create(new { codigo }) };
        using var response = await EnviarAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        if (!response.IsSuccessStatusCode) throw new ServicioExternoNoDisponibleException("No fue posible verificar la identidad con Información.");
        try
        {
            var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            return body.GetProperty("valido").GetBoolean();
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        { throw new ServicioExternoNoDisponibleException("La verificación de Información tiene un formato inválido."); }
    }
    public Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
        ObtenerAsync<RepartidorResumenDto>($"api/informacion/repartidores/codigo/{Uri.EscapeDataString(codigo)}", cancellationToken);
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
        using var request = new HttpRequestMessage(HttpMethod.Get, ruta);
        using var response = await EnviarAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new ServicioExternoNoDisponibleException("ms-info no está disponible.");
        }

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) throw new PermisoDenegadoException();
        if (!response.IsSuccessStatusCode) throw new ServicioExternoNoDisponibleException("Información respondió con un error.");
        try
        {
            var body = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            if (body is null || body is PaqueteResumenDto { Id: var p } && p == Guid.Empty
                || body is ClienteResumenDto { Id: var c } && c == Guid.Empty
                || body is RepartidorResumenDto { Id: var r } && r == Guid.Empty)
                throw new JsonException();
            return body;
        }
        catch (JsonException) { throw new ServicioExternoNoDisponibleException("Información respondió con un formato inválido."); }
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpRequestMessage request, CancellationToken ct)
    {
        try { return await http.SendAsync(request, ct); }
        catch (HttpRequestException) { throw new ServicioExternoNoDisponibleException("Información no está disponible."); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new ServicioExternoNoDisponibleException("Información excedió el tiempo de respuesta."); }
        catch (Polly.Timeout.TimeoutRejectedException) { throw new ServicioExternoNoDisponibleException("Información excedió el tiempo de respuesta."); }
        catch (Polly.CircuitBreaker.BrokenCircuitException) { throw new ServicioExternoNoDisponibleException("Información no está disponible temporalmente."); }
    }
}
