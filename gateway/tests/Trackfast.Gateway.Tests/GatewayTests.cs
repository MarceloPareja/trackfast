using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ec.edu.espe.trackfast.Tests;

public class GatewayTests
{
    static GatewayTests() =>
        Environment.SetEnvironmentVariable("Jwt__Key", "clave-de-pruebas-trackfast-gateway-32");

    [Fact]
    public async Task HealthEndpointIsAvailable()
    {
        // Arrange
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRouteRejectsRequestsWithoutToken()
    {
        // Arrange
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/api/informacion/clientes");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api/mapa/entregas/00000000-0000-0000-0000-000000000001/traza", 401)]
    [InlineData("/api/mapa/seguimiento/codigo-sintetico", 502)]
    [InlineData("/api/entregas/rastreo/codigo-sintetico", 502)]
    public async Task RutasPublicasDeMapaYTornoNoExigenJWTYLasPrivadasSi(string path, int estado)
    {
        // Arrange
        using var factory = CreateFactory().WithWebHostBuilder(b => b.ConfigureAppConfiguration((_, c) =>
            c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ReverseProxy:Clusters:mapa:Destinations:d1:Address"] = "http://127.0.0.1:1/",
                ["ReverseProxy:Clusters:entregas:Destinations:d1:Address"] = "http://127.0.0.1:1/"
            })));
        using var client = factory.CreateClient();
        // Act
        using var response = await client.GetAsync(path);
        // Assert
        Assert.Equal(estado, (int)response.StatusCode);
    }

    [Fact]
    public async Task CorrelationIdIsReturnedToTheClient()
    {
        // Arrange
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("X-Correlation-Id", "correlacion-de-prueba");

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        Assert.True(response.Headers.TryGetValues("X-Correlation-Id", out var values));
        Assert.Contains("correlacion-de-prueba", values!);
    }

    private static WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            Environment.SetEnvironmentVariable("Jwt__Key", "clave-de-pruebas-trackfast-gateway-32");
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "clave-de-pruebas-trackfast-gateway-32",
                    ["Jwt:Issuer"] = "trackfast",
                    ["Jwt:Audience"] = "trackfast-clients"
                }));
        });
}
