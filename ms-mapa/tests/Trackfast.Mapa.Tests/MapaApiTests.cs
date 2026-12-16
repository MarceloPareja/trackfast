using System.Net;
using System.Text.Json;
using ec.edu.espe.trackfast.Mapa;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ec.edu.espe.trackfast.Tests;

public sealed class MapaApiTests
{
    [Fact]
    public async Task SeguimientoPublicoDevuelveTrayectoriaSinIdentificadoresPrivados()
    {
        // Arrange
        await using var factory = Factory();
        using var client = factory.CreateClient();
        // Act
        using var response = await client.GetAsync("/api/mapa/seguimiento/" + new string('A', 64));
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
        Assert.True(document.RootElement.TryGetProperty("geometriaCalculada", out var geometry));
        Assert.Equal("LineString", geometry.GetProperty("type").GetString());
        Assert.Equal(2, geometry.GetProperty("coordinates").GetArrayLength());
        Assert.False(document.RootElement.TryGetProperty("idCliente", out _));
        Assert.False(document.RootElement.TryGetProperty("codigoConfirmacion", out _));
    }

    [Fact]
    public async Task RegistrarPosicionExigeAutenticacion()
    {
        // Arrange
        await using var factory = Factory();
        using var client = factory.CreateClient();
        // Act
        using var response = await client.PostAsync($"/api/mapa/entregas/{Guid.NewGuid()}/ubicaciones", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static WebApplicationFactory<ec.edu.espe.trackfast.Program> Factory() =>
        new WebApplicationFactory<ec.edu.espe.trackfast.Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            { ["Jwt:Key"] = "clave-exclusiva-para-pruebas-mapa-32-caracteres" }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IUbicacionRepository>(); services.AddSingleton<IUbicacionRepository, Store>();
                services.RemoveAll<IContextoEntregaClient>(); services.AddSingleton<IContextoEntregaClient, Contexto>();
            });
        });

    private sealed class Store : IUbicacionRepository
    {
        public Task GuardarAsync(Ubicacion posicion, CancellationToken ct) => Task.CompletedTask;
        public Task ComprobarAsync(CancellationToken ct) => Task.CompletedTask;
        public Task<IReadOnlyList<Ubicacion>> LeerAsync(string entrega, DateTime? desde, int limite, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Ubicacion>>([
                new() { Punto = new() { Coordinates = [-79, -2] }, Capturada = DateTime.UtcNow.AddSeconds(-60) },
                new() { Punto = new() { Coordinates = [-79.01, -2.01] }, Capturada = DateTime.UtcNow }]);
    }
    private sealed class Contexto : IContextoEntregaClient
    {
        public Task<ContextoUbicacion> ConsultarAsync(Guid entrega, CancellationToken ct) => Task.FromResult(new ContextoUbicacion
        { IdEntrega = entrega, IdRecorrido = Guid.NewGuid(), Estado = "En progreso", CodigoEmpleado = "EMP-1001", Inicio = DateTimeOffset.UtcNow.AddMinutes(-5) });
        public Task<ContextoUbicacion> RastrearAsync(string codigo, CancellationToken ct) => ConsultarAsync(Guid.NewGuid(), ct);
    }
}
