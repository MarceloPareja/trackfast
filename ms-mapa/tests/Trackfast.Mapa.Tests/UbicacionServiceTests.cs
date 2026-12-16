using ec.edu.espe.trackfast.Mapa;

namespace ec.edu.espe.trackfast.Tests;

public sealed class UbicacionServiceTests
{
    [Theory]
    [InlineData(-91, -78)]
    [InlineData(91, -78)]
    [InlineData(-2, -181)]
    [InlineData(-2, 181)]
    [InlineData(double.NaN, -78)]
    public void CoordenadasInvalidasSeRechazan(double latitud, double longitud)
    {
        // Arrange
        var entrada = new RegistrarUbicacion { Latitud = latitud, Longitud = longitud, Capturada = DateTimeOffset.UtcNow };
        // Act
        var error = Record.Exception(() => UbicacionService.Validar(entrada, DateTimeOffset.UtcNow));
        // Assert
        Assert.IsType<MapaException>(error);
    }

    [Fact]
    public void CapturaFuturaSeRechaza()
    {
        // Arrange
        var ahora = new DateTimeOffset(2026, 12, 15, 17, 0, 0, TimeSpan.Zero);
        var entrada = new RegistrarUbicacion { Latitud = -2, Longitud = -79, Capturada = ahora.AddMinutes(2) };
        // Act
        var error = Record.Exception(() => UbicacionService.Validar(entrada, ahora));
        // Assert
        Assert.IsType<MapaException>(error);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.PositiveInfinity)]
    public void PrecisionInvalidaSeRechaza(double precision)
    {
        // Arrange
        var entrada = new RegistrarUbicacion { Latitud = -2, Longitud = -79, Capturada = DateTimeOffset.UtcNow, PrecisionMetros = precision };
        // Act
        var error = Record.Exception(() => UbicacionService.Validar(entrada, DateTimeOffset.UtcNow));
        // Assert
        Assert.IsType<MapaException>(error);
    }

    [Fact]
    public void GeoJsonConservaOrdenLongitudLatitud()
    {
        // Arrange
        var entrada = new RegistrarUbicacion { Latitud = -0.1807, Longitud = -78.4678, Capturada = DateTimeOffset.UtcNow };
        // Act
        var punto = UbicacionService.CrearPunto(entrada);
        // Assert
        Assert.Equal(new[] { -78.4678, -0.1807 }, punto.Coordinates);
        Assert.Equal("Point", punto.Type);
    }

    [Theory]
    [InlineData("Asignada")]
    [InlineData("Completada")]
    [InlineData("Cancelada")]
    public void ClienteNoVeUbicacionFueraDeEntregaActiva(string estado)
    {
        // Arrange
        var contexto = new ContextoUbicacion { Estado = estado };
        // Act
        var visible = UbicacionService.EsVisibleParaCliente(contexto);
        // Assert
        Assert.False(visible);
    }

    [Theory]
    [InlineData("En progreso")]
    [InlineData("Retrasada")]
    public void ClienteVeUbicacionSoloMientrasSuEntregaEstaActiva(string estado)
    {
        // Arrange
        var contexto = new ContextoUbicacion { Estado = estado };
        // Act
        var visible = UbicacionService.EsVisibleParaCliente(contexto);
        // Assert
        Assert.True(visible);
    }
}
