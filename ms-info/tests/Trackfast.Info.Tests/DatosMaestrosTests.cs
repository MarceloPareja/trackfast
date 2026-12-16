using System.Net;
using System.Net.Http.Json;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Tests.Clientes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ec.edu.espe.trackfast.Tests;

[Collection(nameof(ClienteApiCollection))]
public sealed class DatosMaestrosTests(ClienteApiFixture database)
{
    [Fact]
    public async Task RegistrarRepartidorPermiteResolverCodigoDeEmpleado()
    {
        // Arrange
        await using var factory = CrearFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackfastInfoDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        TestIdentity.Autorizar(client);
        var entrada = new { cedula = "0923456784", nombres = "Luis", apellidos = "Mora", correo = "luis@example.com",
            celular = "0991234567", codigoEmpleado = "EMP-001", capacidadMaxima = 10, disponible = true };
        // Act
        using var creado = await client.PostAsJsonAsync("/api/informacion/repartidores", entrada);
        using var consultado = await client.GetAsync("/api/informacion/repartidores/codigo/EMP-001");
        // Assert
        Assert.Equal(HttpStatusCode.Created, creado.StatusCode);
        Assert.Equal(HttpStatusCode.OK, consultado.StatusCode);
    }

    [Fact]
    public async Task RepartidorDuplicadoRespondeConflicto()
    {
        // Arrange
        await using var factory = CrearFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackfastInfoDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        TestIdentity.Autorizar(client);
        var entrada = new { cedula = "0923456784", nombres = "Luis", apellidos = "Mora", correo = "luis@example.com",
            celular = "0991234567", codigoEmpleado = "EMP-001", capacidadMaxima = 10, disponible = true };
        using var primero = await client.PostAsJsonAsync("/api/informacion/repartidores", entrada);
        // Act
        using var duplicado = await client.PostAsJsonAsync("/api/informacion/repartidores", entrada);
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, duplicado.StatusCode);
    }

    private WebApplicationFactory<Program> CrearFactory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?> { ["SeedTestingData"] = "false", ["Jwt:Key"] = TestIdentity.Key }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<TrackfastInfoDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<TrackfastInfoDbContext>>();
            services.AddDbContext<TrackfastInfoDbContext>(options => options.UseNpgsql(database.ConnectionString));
        });
    });
}
