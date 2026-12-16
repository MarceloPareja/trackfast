using System.Net;
using ec.edu.espe.trackfast.Mapa;

namespace ec.edu.espe.trackfast.Tests;

public sealed class RutaHttpTests
{
    [Theory]
    [InlineData(200, "{\"code\":\"NoRoute\"}", 422)]
    [InlineData(500, "<html>Error</html>", 503)]
    [InlineData(429, "{}", 503)]
    [InlineData(200, "{}", 503)]
    [InlineData(200, "no-json", 503)]
    [InlineData(200, "{\"code\":\"Ok\",\"routes\":[]}", 503)]
    public async Task FallosDelMotorNoFabricanUnaRuta(int status, string body, int esperado)
    {
        // Arrange
        using var http = new HttpClient(new Handler(status, body)) { BaseAddress = new Uri("http://motor.test/") };
        var service = new RutaService(http);
        // Act
        var error = await Record.ExceptionAsync(() => service.CalcularAsync(new() { Coordenadas = [[-79, -2], [-79.1, -2.1]] }, default));
        // Assert
        Assert.Equal(esperado, Assert.IsType<MapaException>(error).Estado);
    }

    [Fact]
    public async Task TraduceDistanciaTiempoYGeoJson()
    {
        // Arrange
        using var http = new HttpClient(new Handler(200, """{"code":"Ok","routes":[{"distance":123,"duration":45,"geometry":{"type":"LineString","coordinates":[[-79,-2],[-79.1,-2.1]]}}]}""")) { BaseAddress = new Uri("http://motor.test/") };
        var service = new RutaService(http);
        // Act
        var resultado = await service.CalcularAsync(new() { Coordenadas = [[-79, -2], [-79.1, -2.1]] }, default);
        // Assert
        Assert.Equal(123, resultado.DistanciaMetros);
        Assert.Equal(45, resultado.DuracionSegundos);
        Assert.Equal("LineString", resultado.Geometria.GetProperty("type").GetString());
    }

    [Fact]
    public async Task CancelacionDelSolicitanteSePropaga()
    {
        // Arrange
        using var http = new HttpClient(new Handler(200, "{}")) { BaseAddress = new Uri("http://motor.test/") };
        var service = new RutaService(http);
        using var cancelacion = new CancellationTokenSource(); cancelacion.Cancel();
        // Act
        var error = await Record.ExceptionAsync(() => service.CalcularAsync(new() { Coordenadas = [[-79, -2], [-79.1, -2.1]] }, cancelacion.Token));
        // Assert
        Assert.IsAssignableFrom<OperationCanceledException>(error);
    }

    private sealed class Handler(int status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        { cancellationToken.ThrowIfCancellationRequested(); return Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body) }); }
    }
}
