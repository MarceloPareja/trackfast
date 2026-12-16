using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.PostgreSql;
using ec.edu.espe.trackfast.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ec.edu.espe.trackfast.Tests.Autenticacion;

public sealed class AutenticacionApiTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:16-alpine").Build();
    private WebApplicationFactory<Program> factory = null!;
    public async Task InitializeAsync()
    {
        await database.StartAsync();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Testing");
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = database.GetConnectionString(), ["SeedTestingData"] = "true",
                ["Jwt:Key"] = "clave-autenticacion-api-tests-exclusiva-32-caracteres"
            }));
            b.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TrackfastAuthDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TrackfastAuthDbContext>>();
                services.AddDbContext<TrackfastAuthDbContext>(o => o.UseNpgsql(database.GetConnectionString()));
                services.PostConfigure<Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions>("Bearer", o =>
                    o.TokenValidationParameters.IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes("clave-autenticacion-api-tests-exclusiva-32-caracteres")));
            });
        });
    }
    public async Task DisposeAsync() { await factory.DisposeAsync(); await database.DisposeAsync(); }

    [Fact]
    public async Task CuentaDeshabilitadaNoIniciaNiRenuevaSesion()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        var refresh = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("refreshToken").GetString();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackfastAuthDbContext>();
        (await db.Cuentas.SingleAsync(x => x.Usuario == "admin")).Activa = false;
        await db.SaveChangesAsync();
        // Act
        using var nuevoLogin = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        using var renovacion = await client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = refresh });
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, nuevoLogin.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, renovacion.StatusCode);
        Assert.DoesNotContain("accessToken", await renovacion.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TokenDeRenovacionCaducadoNoEmiteSesion()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        var refresh = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("refreshToken").GetString();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackfastAuthDbContext>();
        (await db.RefreshTokens.SingleAsync()).Expira = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();
        // Act
        using var renovacion = await client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = refresh });
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, renovacion.StatusCode);
        Assert.DoesNotContain("accessToken", await renovacion.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TokenLeidoPorDosTransaccionesNoSeRevocaDosVeces()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        login.EnsureSuccessStatusCode();
        using var scopeA = factory.Services.CreateScope();
        using var scopeB = factory.Services.CreateScope();
        var a = scopeA.ServiceProvider.GetRequiredService<TrackfastAuthDbContext>();
        var b = scopeB.ServiceProvider.GetRequiredService<TrackfastAuthDbContext>();
        var tokenA = await a.RefreshTokens.SingleAsync();
        var tokenB = await b.RefreshTokens.SingleAsync();
        tokenA.Revocado = DateTime.UtcNow; tokenB.Revocado = DateTime.UtcNow;
        await a.SaveChangesAsync();
        // Act
        var error = await Record.ExceptionAsync(() => b.SaveChangesAsync());
        // Assert
        Assert.IsType<DbUpdateConcurrencyException>(error);
    }

    [Fact]
    public async Task DosRenovacionesSimultaneasSoloConsumenUnaVezElToken()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        var refresh = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("refreshToken").GetString();
        // Act
        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = refresh })));
        // Assert
        try
        {
            Assert.Single(responses, x => x.StatusCode == HttpStatusCode.OK);
            Assert.Equal(7, responses.Count(x => x.StatusCode == HttpStatusCode.Unauthorized));
        }
        finally { foreach (var response in responses) response.Dispose(); }
    }

    [Fact]
    public async Task RenovacionRotaTokenYCierreLoRevoca()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "admin", clave = "Admin123!" });
        var primero = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("refreshToken").GetString();
        // Act
        using var renovado = await client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = primero });
        var tokens = await renovado.Content.ReadFromJsonAsync<JsonElement>();
        using var reutilizado = await client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = primero });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        var segundo = tokens.GetProperty("refreshToken").GetString();
        using var cerrado = await client.PostAsJsonAsync("/api/autenticacion/cerrar-sesion", new { refreshToken = segundo });
        using var trasCierre = await client.PostAsJsonAsync("/api/autenticacion/renovar", new { refreshToken = segundo });
        // Assert
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renovado.StatusCode);
        Assert.NotEqual(primero, segundo);
        Assert.Equal(HttpStatusCode.Unauthorized, reutilizado.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, cerrado.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, trasCierre.StatusCode);
    }

    [Theory]
    [InlineData("admin", "incorrecta")]
    [InlineData("no-existe", "Admin123!")]
    public async Task CredencialesInvalidasNoEmitenTokens(string usuario, string clave)
    {
        // Arrange
        using var client = factory.CreateClient();
        // Act
        using var response = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario, clave });
        var json = await response.Content.ReadAsStringAsync();
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain("accessToken", json);
        Assert.DoesNotContain("hashClave", json);
    }

    [Fact]
    public async Task RepartidorNoPuedeAdministrarCuentas()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var login = await client.PostAsJsonAsync("/api/autenticacion/iniciar-sesion", new { usuario = "repartidor", clave = "Repartidor123!" });
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("accessToken").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        // Act
        using var response = await client.GetAsync("/api/autenticacion/cuentas");
        using var validado = await client.PostAsJsonAsync("/api/autenticacion/validar", new { });
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, validado.StatusCode);
        Assert.Contains("Repartidor", await validado.Content.ReadAsStringAsync());
    }
}
