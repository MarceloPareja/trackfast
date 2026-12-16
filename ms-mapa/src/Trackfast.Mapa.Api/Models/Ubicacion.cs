using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace ec.edu.espe.trackfast.Mapa;

public sealed class Ubicacion
{
    [BsonId] public string Id { get; set; } = string.Empty;
    [BsonElement("entrega_ref")] public string EntregaRef { get; set; } = string.Empty;
    [BsonElement("recorrido_ref")] public string RecorridoRef { get; set; } = string.Empty;
    [BsonElement("punto")] public PuntoGeoJson Punto { get; set; } = new();
    [BsonElement("capturada")] public DateTime Capturada { get; set; }
    [BsonElement("precision_metros")] public double PrecisionMetros { get; set; }
}

public sealed class Traza
{
    [BsonId] public string Id { get; set; } = string.Empty;
    [BsonElement("recorrido_ref")] public string RecorridoRef { get; set; } = string.Empty;
    [BsonElement("estado")] public string Estado { get; set; } = "activa";
    [BsonElement("actualizada_en")] public DateTime ActualizadaEn { get; set; }
    [BsonElement("ultima_ubicacion")] public Ubicacion? UltimaUbicacion { get; set; }
    [BsonElement("geometria_calculada")] public LineaGeoJson? GeometriaCalculada { get; set; }
}
