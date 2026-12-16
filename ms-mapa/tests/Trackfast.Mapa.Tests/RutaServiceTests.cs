using ec.edu.espe.trackfast.Mapa;

namespace ec.edu.espe.trackfast.Tests;

public sealed class RutaServiceTests
{
    [Fact]
    public void RutaRespetaOrdenYFormatoDeOSRM()
    {
        // Arrange
        var dto = new SolicitudRuta { Coordenadas = [[-78.4678, -0.1807], [-78.4669, -0.1798]] };
        // Act
        var ruta = RutaService.ConstruirRuta(dto);
        // Assert
        Assert.StartsWith("route/v1/driving/-78.4678,-0.1807;-78.4669,-0.1798?", ruta);
        Assert.Contains("geometries=geojson", ruta);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(101)]
    public void RutaRechazaCantidadInvalidaDePuntos(int cantidad)
    {
        // Arrange
        var dto = new SolicitudRuta { Coordenadas = Enumerable.Range(0, cantidad).Select(_ => new[] { -79d, -2d }).ToArray() };
        // Act
        var error = Record.Exception(() => RutaService.ConstruirRuta(dto));
        // Assert
        Assert.IsType<MapaException>(error);
    }

    [Theory]
    [InlineData(-181, -2)]
    [InlineData(-79, 91)]
    [InlineData(double.NaN, -2)]
    public void RutaRechazaCoordenadasInvalidas(double longitud, double latitud)
    {
        // Arrange
        var dto = new SolicitudRuta { Coordenadas = [[longitud, latitud], [-79, -2]] };
        // Act
        var error = Record.Exception(() => RutaService.ConstruirRuta(dto));
        // Assert
        Assert.IsType<MapaException>(error);
    }
}
