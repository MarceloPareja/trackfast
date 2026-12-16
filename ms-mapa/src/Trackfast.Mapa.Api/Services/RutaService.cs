using System.Text.Json;
using System.Globalization;

namespace ec.edu.espe.trackfast.Mapa;

public interface IRutaService
{
    Task<RutaCalculada> CalcularAsync(SolicitudRuta dto, CancellationToken ct);
}

public sealed class RutaService(HttpClient http) : IRutaService
{
    public static string ConstruirRuta(SolicitudRuta dto)
    {
        if (dto?.Coordenadas is null || dto.Coordenadas.Length is < 2 or > 100)
            throw new MapaException("La ruta requiere entre 2 y 100 puntos [longitud, latitud].");
        foreach (var punto in dto.Coordenadas)
            if (punto is null || punto.Length != 2 || !double.IsFinite(punto[0]) || !double.IsFinite(punto[1])
                || punto[0] is < -180 or > 180 || punto[1] is < -90 or > 90)
                throw new MapaException("Coordenadas de ruta invÃ¡lidas.");
        var coordenadas = string.Join(';', dto.Coordenadas.Select(p => string.Join(',', p.Select(n => n.ToString("R", CultureInfo.InvariantCulture)))));
        return $"route/v1/driving/{coordenadas}?overview=full&geometries=geojson&steps=false";
    }

    public async Task<RutaCalculada> CalcularAsync(SolicitudRuta dto, CancellationToken ct)
    {
        var ruta = ConstruirRuta(dto);
        try
        {
            using var respuesta = await http.GetAsync(ruta, ct);
            if (!respuesta.IsSuccessStatusCode) throw new MapaException("El motor de rutas no estÃ¡ disponible.", 503);
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(ct));
            var raiz = json.RootElement;
            if (raiz.GetProperty("code").GetString() == "NoRoute") throw new MapaException("No existe una ruta vial para esos puntos.", 422);
            if (raiz.GetProperty("code").GetString() != "Ok") throw new JsonException();
            var calculada = raiz.GetProperty("routes")[0];
            var distancia = calculada.GetProperty("distance").GetDouble();
            var duracion = calculada.GetProperty("duration").GetDouble();
            var geometria = calculada.GetProperty("geometry");
            if (!double.IsFinite(distancia) || distancia < 0 || !double.IsFinite(duracion) || duracion < 0
                || geometria.GetProperty("type").GetString() != "LineString"
                || geometria.GetProperty("coordinates").GetArrayLength() < 2) throw new JsonException();
            return new RutaCalculada { DistanciaMetros = distancia, DuracionSegundos = duracion, Geometria = geometria.Clone() };
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new MapaException("El motor de rutas excediÃ³ el tiempo de espera.", 503); }
        catch (Exception e) when (e is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        { throw new MapaException("Respuesta invÃ¡lida o indisponibilidad del motor de rutas.", 503); }
    }
}
