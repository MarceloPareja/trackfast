namespace ec.edu.espe.trackfast.Mapa;

public sealed class RegistrarUbicacion
{
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public double PrecisionMetros { get; set; }
    public DateTimeOffset Capturada { get; set; }
}

public sealed class PuntoGeoJson
{
    [MongoDB.Bson.Serialization.Attributes.BsonElement("type")]
    public string Type { get; set; } = "Point";
    [MongoDB.Bson.Serialization.Attributes.BsonElement("coordinates")]
    public double[] Coordinates { get; set; } = [];
}

public sealed class ContextoUbicacion
{
    public Guid IdEntrega { get; set; }
    public Guid IdRecorrido { get; set; }
    public string CodigoEmpleado { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTimeOffset? Inicio { get; set; }
    public IReadOnlyList<IncidenciaPublica> Incidencias { get; set; } = [];
}

public sealed class IncidenciaPublica
{
    public string Tipo { get; set; } = string.Empty;
    public DateTimeOffset Reportada { get; set; }
}

public sealed class LineaGeoJson
{
    [MongoDB.Bson.Serialization.Attributes.BsonElement("type")]
    public string Type { get; set; } = "LineString";
    [MongoDB.Bson.Serialization.Attributes.BsonElement("coordinates")]
    public double[][] Coordinates { get; set; } = [];
}

public sealed class SeguimientoPublico
{
    public PuntoGeoJson Punto { get; set; } = new();
    public DateTime Capturada { get; set; }
    public double PrecisionMetros { get; set; }
    public LineaGeoJson? GeometriaCalculada { get; set; }
    public IReadOnlyList<IncidenciaPublica> Incidencias { get; set; } = [];
    public int ProximaConsultaSegundos { get; set; } = 120;
}
