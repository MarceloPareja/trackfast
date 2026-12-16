using System.Net.Http.Json;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Data.Seed;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ec.edu.espe.trackfast.Tests.Clientes;

namespace ec.edu.espe.trackfast.Tests.Seed;

[Collection(nameof(ClienteApiCollection))]
public sealed class TestingDatabaseInitializerTests(Clientes.ClienteApiFixture database)
{
    private static readonly (string Tabla, int Total)[] ConteosEsperados =
    [
        ("roles", 2),
        ("permisos", 8),
        ("rol_permiso", 12),
        ("cuentas", 5),
        ("repartidores", 4),
        ("clientes", 11),
        ("paquetes", 12),
        ("recorridos", 3),
        ("entregas", 12),
        ("estados_entrega", 23),
        ("incidencias", 4),
        ("estados_paquete", 34)
    ];

    [Fact]
    public async Task CargaTodasLasTablasYSePuedeRepetir()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CrearFactory(seedTestingData: false);
        using var client = factory.CreateClient();
        TestIdentity.Autorizar(client);

        // Act
        await TestingDatabaseInitializer.InitializeAsync(factory.Services, NullLogger.Instance);
        // Assert
        await ComprobarConteosAsync();

        await TestingDatabaseInitializer.InitializeAsync(factory.Services, NullLogger.Instance);
        await ComprobarConteosAsync();
    }

    [Fact]
    public async Task ElArranqueEnTestingEjecutaElSeedAutomaticamente()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var factory = CrearFactory(seedTestingData: true);
        using var client = factory.CreateClient();
        TestIdentity.Autorizar(client);

        // Act
        var clientes = await client.GetFromJsonAsync<ClienteDto[]>("/api/informacion/clientes");

        // Assert
        Assert.NotNull(clientes);
        Assert.Equal(11, clientes!.Length);
        Assert.Contains(clientes, cliente => cliente.Cedula == "0923456784");
        Assert.Contains(clientes, cliente => cliente.Cedula == "1756789044");
    }

    private WebApplicationFactory<Program> CrearFactory(bool seedTestingData) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SeedTestingData"] = seedTestingData.ToString(), ["Jwt:Key"] = TestIdentity.Key
                }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TrackfastInfoDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TrackfastInfoDbContext>>();
                services.AddDbContext<TrackfastInfoDbContext>(options =>
                    options.UseNpgsql(database.ConnectionString));
            });
        });

    private async Task ComprobarConteosAsync()
    {
        await using var connection = new NpgsqlConnection(database.ConnectionString);
        await connection.OpenAsync();

        foreach (var (tabla, total) in ConteosEsperados)
        {
            await using var command = new NpgsqlCommand($"SELECT count(*) FROM {tabla}", connection);
            var obtenido = (long)(await command.ExecuteScalarAsync())!;
            Assert.Equal(total, obtenido);
        }
    }
}
