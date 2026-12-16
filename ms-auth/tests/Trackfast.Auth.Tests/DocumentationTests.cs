using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ec.edu.espe.trackfast.Tests;

public class DocumentationTests
{
    static DocumentationTests() =>
        Environment.SetEnvironmentVariable("Jwt__Key", "clave-de-pruebas-trackfast-auth-32");

    [Fact]
    public async Task SwaggerUiIsAvailableInDevelopment()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CreateFactory("Development");
        using var client = CreateClient(factory);

        // Act
        using var response = await client.GetAsync("/swagger/index.html");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("swagger-ui-bundle.js", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OpenApiDocumentIdentifiesTheAuthService()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CreateFactory("Development");
        using var client = CreateClient(factory);

        // Act
        using var response = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var info = document.RootElement.GetProperty("info");
        Assert.Equal("Trackfast - Autenticación", info.GetProperty("title").GetString());
        Assert.Equal("v1", info.GetProperty("version").GetString());

        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/autenticacion/iniciar-sesion").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/autenticacion/renovar").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/autenticacion/validar").TryGetProperty("post", out _));
    }

    [Theory]
    [InlineData("Testing")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public async Task DocumentationIsNotExposedOutsideDevelopment(string environment)
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CreateFactory(environment);
        using var client = CreateClient(factory);

        // Act
        using var uiResponse = await client.GetAsync("/swagger/index.html");
        using var documentResponse = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, uiResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, documentResponse.StatusCode);
    }

    [Fact]
    public async Task HealthEndpointIsAvailable()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CreateFactory("Testing");
        using var client = CreateClient(factory);

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            Environment.SetEnvironmentVariable("Jwt__Key", "clave-de-pruebas-trackfast-auth-32");
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SeedTestingData"] = "false",
                    ["Jwt:Key"] = "clave-de-pruebas-trackfast-auth-32"
                }));
        });

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
}
