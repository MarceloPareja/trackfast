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
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRouteRejectsRequestsWithoutToken()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/informacion/clientes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CorrelationIdIsReturnedToTheClient()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("X-Correlation-Id", "correlacion-de-prueba");

        using var response = await client.SendAsync(request);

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
