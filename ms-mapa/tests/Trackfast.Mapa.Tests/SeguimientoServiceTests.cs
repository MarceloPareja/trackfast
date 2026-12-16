using ec.edu.espe.trackfast.Mapa;

namespace ec.edu.espe.trackfast.Tests;

public sealed class SeguimientoServiceTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 15, 17, 5, 0, TimeSpan.Zero);

    [Fact]
    public async Task RepartidorAjenoNoPuedeGuardarPosiciones()
    {
        // Arrange
        var store = new Store();
        var service = new SeguimientoService(store, new Contexto(), new Reloj());
        // Act
        var error = await Assert.ThrowsAsync<MapaException>(() => service.RegistrarAsync(Guid.NewGuid(), "OTRO", Entrada(), default));
        // Assert
        Assert.Equal(403, error.Estado);
        Assert.Empty(store.Posiciones);
    }

    [Fact]
    public async Task RepartidorAsignadoGuardaCoordenadasEnGeoJson()
    {
        // Arrange
        var store = new Store();
        var service = new SeguimientoService(store, new Contexto(), new Reloj());
        // Act
        var posicion = await service.RegistrarAsync(Guid.NewGuid(), "EMP-001", Entrada(), default);
        // Assert
        Assert.Single(store.Posiciones);
        Assert.Equal(new[] { -79d, -2d }, posicion.Punto.Coordinates);
    }

    [Theory]
    [InlineData("Asignada")]
    [InlineData("Completada")]
    [InlineData("Cancelada")]
    public async Task SeguimientoPublicoOcultaEntregasNoActivas(string estado)
    {
        // Arrange
        var service = new SeguimientoService(new Store(), new Contexto { Estado = estado }, new Reloj());
        // Act
        var error = await Assert.ThrowsAsync<MapaException>(() => service.PublicoAsync(new string('A', 64), default));
        // Assert
        Assert.Equal(404, error.Estado);
    }

    [Fact]
    public async Task SeguimientoPublicoNoExponePosicionesCaducadas()
    {
        // Arrange
        var store = new Store();
        store.Posiciones.Add(new Ubicacion { Capturada = Ahora.AddMinutes(-3).UtcDateTime });
        var service = new SeguimientoService(store, new Contexto(), new Reloj());
        // Act
        var error = await Assert.ThrowsAsync<MapaException>(() => service.PublicoAsync(new string('A', 64), default));
        // Assert
        Assert.Equal(404, error.Estado);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public async Task HistorialRechazaLimitesNoAcotados(int limite)
    {
        // Arrange
        var service = new SeguimientoService(new Store(), new Contexto(), new Reloj());
        // Act
        var error = await Assert.ThrowsAsync<MapaException>(() => service.HistorialAsync(Guid.NewGuid(), null, limite, default));
        // Assert
        Assert.Equal(400, error.Estado);
    }

    private static RegistrarUbicacion Entrada() => new() { Latitud = -2, Longitud = -79, Capturada = Ahora };
    private sealed class Reloj : TimeProvider { public override DateTimeOffset GetUtcNow() => Ahora; }
    private sealed class Contexto : IContextoEntregaClient
    {
        public string Estado { get; init; } = "En progreso";
        public Task<ContextoUbicacion> ConsultarAsync(Guid entrega, CancellationToken ct) => Task.FromResult(new ContextoUbicacion
        { IdEntrega = entrega, IdRecorrido = Guid.NewGuid(), CodigoEmpleado = "EMP-001", Estado = Estado, Inicio = Ahora.AddMinutes(-5) });
        public Task<ContextoUbicacion> RastrearAsync(string codigo, CancellationToken ct) => ConsultarAsync(Guid.NewGuid(), ct);
    }
    private sealed class Store : IUbicacionRepository
    {
        public List<Ubicacion> Posiciones { get; } = [];
        public Task GuardarAsync(Ubicacion posicion, CancellationToken ct) { Posiciones.Add(posicion); return Task.CompletedTask; }
        public Task<IReadOnlyList<Ubicacion>> LeerAsync(string entrega, DateTime? desde, int limite, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Ubicacion>>(Posiciones);
        public Task ComprobarAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
