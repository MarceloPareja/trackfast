using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ec.edu.espe.trackfast.Tests;

public sealed class AutorizacionTests
{
    [Fact]
    public async Task UsuarioNoAutorizadoNoPuedeCrearClientes()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            { ["SeedTestingData"] = "false", ["Jwt:Key"] = "clave-exclusiva-pruebas-trackfast-32-caracteres" }));
        });
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        // Act
        using var response = await client.PostAsJsonAsync("/api/informacion/clientes", new { });
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
