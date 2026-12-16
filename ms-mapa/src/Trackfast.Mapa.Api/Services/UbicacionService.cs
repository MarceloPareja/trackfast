namespace ec.edu.espe.trackfast.Mapa;

public sealed class UbicacionService
{
    public static void Validar(RegistrarUbicacion entrada, DateTimeOffset ahora)
    {
        if (!double.IsFinite(entrada.Latitud) || entrada.Latitud is < -90 or > 90
            || !double.IsFinite(entrada.Longitud) || entrada.Longitud is < -180 or > 180
            || !double.IsFinite(entrada.PrecisionMetros) || entrada.PrecisionMetros < 0)
            throw new MapaException("Las coordenadas o la precisiÃ³n son invÃ¡lidas.");
        if (entrada.Capturada > ahora.AddSeconds(30) || entrada.Capturada < ahora.AddHours(-24))
            throw new MapaException("La captura debe corresponder a las Ãºltimas 24 horas y no estar en el futuro.");
    }

    public static PuntoGeoJson CrearPunto(RegistrarUbicacion entrada) => new()
    {
        Coordinates = [entrada.Longitud, entrada.Latitud]
    };

    public static bool EsVisibleParaCliente(ContextoUbicacion contexto) =>
        contexto.Estado is "En progreso" or "Retrasada";
}
