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
    public async Task OpenApiDocumentIdentifiesTheDeliveryService()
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
        Assert.Equal("Trackfast - Entregas", info.GetProperty("title").GetString());
        Assert.Equal("v1", info.GetProperty("version").GetString());

        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/entregas").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/entregas/{id}/estado").TryGetProperty("patch", out _));
        Assert.True(paths.GetProperty("/api/entregas/recorridos").TryGetProperty("post", out _));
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

    [Fact]
    public void ReadmeDescribesTheDeliveryService()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        var readme = File.ReadAllText(FindRepositoryFile("ms-entregas", "README.md"));

        // Assert
        Assert.Contains("/api/entregas", readme);
        Assert.Contains("ms-info", readme);
        Assert.Contains("JWT", readme);
    }

    [Fact]
    public void ApiDocumentationExists()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        var document = File.ReadAllText(FindRepositoryFile("ms-entregas", "docs", "api", "ENTREGAS.md"));

        // Assert
        Assert.Contains("/api/entregas", document);
        Assert.Contains("contexto", document);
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

    private static string FindRepositoryFile(params string[] parts)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "docs", "05-datos")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return Path.Combine([directory!.FullName, .. parts]);
    }
}
