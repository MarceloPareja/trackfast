using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace ec.edu.espe.trackfast.Mapa;

public sealed class MongoUbicacionRepository(IMongoDatabase database) : IUbicacionRepository
{
    private readonly IMongoCollection<Ubicacion> _posiciones = database.GetCollection<Ubicacion>("ubicaciones");
    private readonly IMongoCollection<Traza> _trazas = database.GetCollection<Traza>("trazas");
    private readonly SemaphoreSlim _semaforo = new(1, 1);
    private bool _inicializado;

    private async Task InicializarAsync(CancellationToken ct)
    {
        await _semaforo.WaitAsync(ct);
        try
        {
            if (_inicializado) return;
            await _posiciones.Indexes.CreateManyAsync([
                new CreateIndexModel<Ubicacion>(Builders<Ubicacion>.IndexKeys.Ascending(x => x.EntregaRef).Descending(x => x.Capturada), new CreateIndexOptions { Unique = true }),
                new CreateIndexModel<Ubicacion>(Builders<Ubicacion>.IndexKeys.Geo2DSphere("punto"))
            ], ct);
            _inicializado = true;
        }
        finally { _semaforo.Release(); }
    }

    public async Task GuardarAsync(Ubicacion posicion, CancellationToken ct)
    {
        await InicializarAsync(ct);
        var utc = posicion.Capturada.ToUniversalTime();
        posicion.Capturada = new DateTime(utc.Ticks - utc.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
        try { await _posiciones.InsertOneAsync(posicion, cancellationToken: ct); }
        catch (MongoWriteException error) when (error.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            var existente = await _posiciones.Find(x => x.EntregaRef == posicion.EntregaRef && x.Capturada == posicion.Capturada).FirstOrDefaultAsync(ct);
            if (existente is null || !existente.Punto.Coordinates.SequenceEqual(posicion.Punto.Coordinates) || existente.PrecisionMetros != posicion.PrecisionMetros)
                throw new MapaException("Captura distinta para el mismo instante.", 409);
            posicion.Id = existente.Id;
        }

        // ProyecciÃ³n reconstruible: un reintento idÃ©ntico tambiÃ©n repara esta proyecciÃ³n
        // si el proceso se interrumpiÃ³ despuÃ©s de guardar la posiciÃ³n.
        await _trazas.UpdateOneAsync(x => x.Id == posicion.EntregaRef,
            Builders<Traza>.Update.SetOnInsert(x => x.RecorridoRef, posicion.RecorridoRef)
                .SetOnInsert(x => x.Estado, "activa").SetOnInsert(x => x.ActualizadaEn, DateTime.UnixEpoch),
            new UpdateOptions { IsUpsert = true }, ct);
        var puntos = await LeerAsync(posicion.EntregaRef, null, 1000, ct);
        var ultima = puntos.Last();
        var filtro = Builders<Traza>.Filter.Eq(x => x.Id, posicion.EntregaRef)
            & Builders<Traza>.Filter.Lte(x => x.ActualizadaEn, ultima.Capturada);
        await _trazas.UpdateOneAsync(filtro, Builders<Traza>.Update.Set(x => x.UltimaUbicacion, ultima)
            .Set(x => x.ActualizadaEn, ultima.Capturada)
            .Set(x => x.GeometriaCalculada, puntos.Count < 2 ? null : new LineaGeoJson { Coordinates = puntos.Select(x => x.Punto.Coordinates).ToArray() }),
            cancellationToken: ct);
    }

    public async Task<IReadOnlyList<Ubicacion>> LeerAsync(string entrega, DateTime? desde, int limite, CancellationToken ct)
    {
        await InicializarAsync(ct);
        var filtro = Builders<Ubicacion>.Filter.Eq(x => x.EntregaRef, entrega);
        if (desde.HasValue) filtro &= Builders<Ubicacion>.Filter.Gte(x => x.Capturada, desde.Value);
        var posiciones = await _posiciones.Find(filtro).SortByDescending(x => x.Capturada).Limit(limite).ToListAsync(ct);
        return posiciones.OrderBy(x => x.Capturada).ToArray();
    }

    public async Task ComprobarAsync(CancellationToken ct) =>
        await database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: ct);
}
