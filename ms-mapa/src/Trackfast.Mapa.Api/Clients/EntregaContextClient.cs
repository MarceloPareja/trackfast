using System.Net;
using System.Text.Json;

namespace ec.edu.espe.trackfast.Mapa;

public sealed class EntregaContextClient(HttpClient http, IHttpContextAccessor accessor) : IContextoEntregaClient
{
    public async Task<ContextoUbicacion> ConsultarAsync(Guid entrega, CancellationToken ct)
    {
        using var documento = await ObtenerAsync($"api/entregas/{entrega}/contexto", ct);
        return Leer(() =>
        {
            var root = documento.RootElement;
            var datos = root.GetProperty("entrega");
            var contexto = new ContextoUbicacion
            {
                IdEntrega = datos.GetProperty("id").GetGuid(), IdRecorrido = datos.GetProperty("idRecorrido").GetGuid(),
                Estado = datos.GetProperty("estado").GetString()!,
                Inicio = datos.GetProperty("inicio").ValueKind == JsonValueKind.Null ? null : datos.GetProperty("inicio").GetDateTimeOffset(),
                CodigoEmpleado = root.GetProperty("repartidor").GetProperty("codigoEmpleado").GetString()!
            };
            Validar(contexto);
            if (string.IsNullOrWhiteSpace(contexto.CodigoEmpleado)) throw new JsonException();
            return contexto;
        });
    }

    public async Task<ContextoUbicacion> RastrearAsync(string codigo, CancellationToken ct)
    {
        using var documento = await ObtenerAsync($"api/entregas/rastreo/{Uri.EscapeDataString(codigo)}", ct);
        return Leer(() =>
        {
            var contexto = documento.RootElement.Deserialize<ContextoUbicacion>(new JsonSerializerOptions(JsonSerializerDefaults.Web))
                ?? throw new JsonException();
            Validar(contexto);
            contexto.Incidencias ??= [];
            return contexto;
        });
    }

    private static ContextoUbicacion Leer(Func<ContextoUbicacion> leer)
    {
        try { return leer(); }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        { throw new MapaException("Respuesta de Entregas inválida.", 503); }
    }

    private static void Validar(ContextoUbicacion contexto)
    {
        if (contexto.IdEntrega == Guid.Empty || contexto.IdRecorrido == Guid.Empty
            || contexto.Estado is not ("Asignada" or "En progreso" or "Retrasada" or "Completada" or "Cancelada"))
            throw new JsonException();
    }

    private async Task<JsonDocument> ObtenerAsync(string ruta, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, ruta);
            var authorization = accessor.HttpContext?.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrEmpty(authorization)) request.Headers.TryAddWithoutValidation("Authorization", authorization);
            using var response = await http.SendAsync(request, ct);
            if (response.StatusCode == HttpStatusCode.NotFound) throw new MapaException("Entrega no encontrada.", 404);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                throw new MapaException("Acceso a la entrega denegado.", (int)response.StatusCode);
            if (!response.IsSuccessStatusCode) throw new MapaException("Entregas no está disponible.", 503);
            return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        }
        catch (HttpRequestException) { throw new MapaException("Entregas no está disponible.", 503); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new MapaException("Entregas excedió el tiempo de respuesta.", 503); }
        catch (JsonException) { throw new MapaException("Respuesta de Entregas inválida.", 503); }
    }
}
