using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ec.edu.espe.trackfast.Tests;

public class DocumentationTests
{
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
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("swagger-ui-bundle.js", await response.Content.ReadAsStringAsync());

        using var scriptResponse = await client.GetAsync("/swagger/swagger-ui-bundle.js");
        Assert.Equal(HttpStatusCode.OK, scriptResponse.StatusCode);

        using var configurationResponse = await client.GetAsync("/swagger/index.js");
        Assert.Equal(HttpStatusCode.OK, configurationResponse.StatusCode);
        Assert.Contains("/swagger/v1/swagger.json", await configurationResponse.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OpenApiDocumentIdentifiesTheInfoService()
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
        Assert.Equal("Trackfast - Gestión de Información", info.GetProperty("title").GetString());
        Assert.Equal("v1", info.GetProperty("version").GetString());

        var paths = document.RootElement.GetProperty("paths");
        var clientes = paths.GetProperty("/api/informacion/clientes");
        Assert.True(clientes.TryGetProperty("get", out _));
        Assert.True(clientes.TryGetProperty("post", out _));
        var cliente = paths.GetProperty("/api/informacion/clientes/{id}");
        Assert.True(cliente.TryGetProperty("get", out _));
        Assert.True(cliente.TryGetProperty("patch", out _));
        Assert.True(cliente.TryGetProperty("delete", out _));
        Assert.True(paths.GetProperty("/api/informacion/clientes/{id}/verificar").TryGetProperty("post", out _));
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

    private static WebApplicationFactory<Program> CreateFactory(string environment) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SeedTestingData"] = "false"
                    , ["Jwt:Key"] = TestIdentity.Key
                }));
        });

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
}
