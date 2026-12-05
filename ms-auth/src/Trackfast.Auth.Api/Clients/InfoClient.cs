using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using ec.edu.espe.trackfast.Exceptions;

namespace ec.edu.espe.trackfast.Clients;

public interface IInfoClient
{
    Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoEmpleadoAsync(
        string codigoEmpleado, CancellationToken cancellationToken = default);
}

/// <summary>
/// Cliente HTTP tipado hacia ms-info. Las llamadas internas no pasan por el
/// gateway; la identidad se propaga con el encabezado Authorization cuando
/// existe y la correlación con X-Correlation-Id.
/// </summary>
public sealed class InfoClient(HttpClient http) : IInfoClient
{
    public async Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoEmpleadoAsync(
        string codigoEmpleado, CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync(
            $"api/informacion/repartidores/codigo/{Uri.EscapeDataString(codigoEmpleado)}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new ServicioExternoNoDisponibleException("ms-info no está disponible.");
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<RepartidorResumenDto>(
            cancellationToken: cancellationToken);
    }
}
