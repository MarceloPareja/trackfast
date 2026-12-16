using ec.edu.espe.trackfast.Mapa;
using MongoDB.Bson;
using MongoDB.Driver;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace ec.edu.espe.trackfast.Tests;

public sealed class MongoRepositoryTests : IAsyncLifetime
{
    private readonly IContainer _mongo = new ContainerBuilder("mongo:8.0")
        .WithName($"trackfast-mapa-tests-{Guid.NewGuid():N}")
        .WithPortBinding(27017, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("Waiting for connections"))
        .Build();
    private IMongoDatabase _database = null!;
    public async Task InitializeAsync()
    {
        await _mongo.StartAsync();
        _database = new MongoClient($"mongodb://{_mongo.Hostname}:{_mongo.GetMappedPublicPort(27017)}").GetDatabase("trackfast_tests");
    }
    public async Task DisposeAsync() => await _mongo.DisposeAsync();

    [Fact]
    public async Task PersistenciaUsaGeoJsonYTrazaDelRecorrido()
    {
        // Arrange
        var repository = new MongoUbicacionRepository(_database);
        var entrega = Guid.NewGuid().ToString();
        var primero = Posicion(entrega, DateTime.UtcNow.AddMinutes(-1));
        var ultimo = Posicion(entrega, DateTime.UtcNow);
        // Act
        await repository.GuardarAsync(primero, default);
        await repository.GuardarAsync(ultimo, default);
        var posiciones = await repository.LeerAsync(entrega, null, 10, default);
        var traza = await _database.GetCollection<BsonDocument>("trazas").Find(new BsonDocument("_id", entrega)).FirstOrDefaultAsync();
        // Assert
        Assert.Equal(2, posiciones.Count);
        Assert.Equal(ultimo.Id, posiciones.Last().Id);
        Assert.NotNull(traza);
        Assert.Equal("LineString", traza["geometria_calculada"]["type"].AsString);
    }

    [Fact]
    public async Task ReintentoDeMismaCapturaEsIdempotente()
    {
        // Arrange
        var repository = new MongoUbicacionRepository(_database);
        var posicion = Posicion(Guid.NewGuid().ToString(), DateTime.UtcNow);
        await repository.GuardarAsync(posicion, default);
        var reintento = Posicion(posicion.EntregaRef, posicion.Capturada);
        // Act
        await repository.GuardarAsync(reintento, default);
        // Assert
        Assert.Equal(posicion.Id, reintento.Id);
        Assert.Single(await repository.LeerAsync(posicion.EntregaRef, null, 10, default));
    }

    [Fact]
    public async Task CapturasDistintasEnElMismoInstanteProducenConflicto()
    {
        // Arrange
        var repository = new MongoUbicacionRepository(_database);
        var posicion = Posicion(Guid.NewGuid().ToString(), DateTime.UtcNow);
        await repository.GuardarAsync(posicion, default);
        var distinta = Posicion(posicion.EntregaRef, posicion.Capturada);
        distinta.Punto.Coordinates = [-78, -1];
        // Act
        var error = await Assert.ThrowsAsync<MapaException>(() => repository.GuardarAsync(distinta, default));
        // Assert
        Assert.Equal(409, error.Estado);
        Assert.Single(await repository.LeerAsync(posicion.EntregaRef, null, 10, default));
    }

    private static Ubicacion Posicion(string entrega, DateTime capturada) => new()
    {
        Id = Guid.NewGuid().ToString(), EntregaRef = entrega, RecorridoRef = "recorrido-prueba",
        Punto = new() { Coordinates = [-79, -2] }, Capturada = capturada, PrecisionMetros = 5
    };
}
