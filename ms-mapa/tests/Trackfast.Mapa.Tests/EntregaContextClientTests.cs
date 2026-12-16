using ec.edu.espe.trackfast.Mapa;
using Microsoft.AspNetCore.Http;

namespace ec.edu.espe.trackfast.Tests;

public sealed class EntregaContextClientTests
{
    [Theory]
    [InlineData("{}")]
    [InlineData("{\"entrega\":{}}")]
    [InlineData("{\"entrega\":null,\"repartidor\":null}")]
    public async Task ContextoIncompletoEsIndisponibilidadNoError500(string body)
    {
        // Arrange
        using var http = new HttpClient(new Handler(body)) { BaseAddress = new Uri("http://entregas.test/") };
        var service = new EntregaContextClient(http, new HttpContextAccessor());
        // Act
        var error = await Record.ExceptionAsync(() => service.ConsultarAsync(Guid.NewGuid(), default));
        // Assert
        Assert.Equal(503, Assert.IsType<MapaException>(error).Estado);
    }

    private sealed class Handler(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(body) });
    }
}
