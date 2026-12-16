using System.Text.Json;

namespace ec.edu.espe.trackfast.Mapa;

public sealed class SolicitudRuta
{
    public double[][] Coordenadas { get; set; } = [];
}

public sealed class RutaCalculada
{
    public double DistanciaMetros { get; set; }
    public double DuracionSegundos { get; set; }
    public JsonElement Geometria { get; set; }
}
