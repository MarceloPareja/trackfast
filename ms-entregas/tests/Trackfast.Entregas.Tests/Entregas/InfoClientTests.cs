using System.Net;
using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.Exceptions;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public sealed class InfoClientTests
{
    [Theory]
    [InlineData("no-json")]
    [InlineData("null")]
    [InlineData("{}")]
    public async Task RespuestaMalformadaEsErrorDeIntegracion(string body)
    {
        // Arrange
        using var http = new HttpClient(new Handler(200, body)) { BaseAddress = new Uri("http://info.test/") };
        var service = new InfoClient(http);
        // Act
        var error = await Record.ExceptionAsync(() => service.ObtenerPaqueteAsync(Guid.NewGuid()));
        // Assert
        Assert.IsType<ServicioExternoNoDisponibleException>(error);
    }

    [Theory]
    [InlineData(401, 403)]
    [InlineData(403, 403)]
    [InlineData(500, 503)]
    [InlineData(503, 503)]
    public async Task ErroresHTTPPreservanContratoDeIntegracion(int upstream, int esperado)
    {
        // Arrange
        using var http = new HttpClient(new Handler(upstream, "{}")) { BaseAddress = new Uri("http://info.test/") };
        var service = new InfoClient(http);
        // Act
        var error = await Record.ExceptionAsync(() => service.ObtenerPaqueteAsync(Guid.NewGuid()));
        // Assert
        Assert.Equal(esperado, Assert.IsAssignableFrom<TrackfastException>(error).StatusCode);
    }

    private sealed class Handler(int status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body) });
    }
}
