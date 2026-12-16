using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Testcontainers.PostgreSql;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public sealed class EntregaDatabase : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder("postgres:16-alpine").WithDatabase("entregas_tests").Build();
    public Task InitializeAsync() => Container.StartAsync();
    public async Task DisposeAsync() => await Container.DisposeAsync();
}

public sealed class EntregaApiTests(EntregaDatabase database) : IClassFixture<EntregaDatabase>, IAsyncLifetime
{
    private const string Key = "clave-exclusiva-entregas-tests-al-menos-32";
    private readonly Info info = new();
    private WebApplicationFactory<Program> factory = null!;
    private HttpClient admin = null!;
    public async Task InitializeAsync()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Testing");
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?> { ["SeedTestingData"] = "false" }));
            b.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TrackfastEntregasDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TrackfastEntregasDbContext>>();
                services.AddDbContext<TrackfastEntregasDbContext>(o => o.UseNpgsql(database.Container.GetConnectionString()));
                services.RemoveAll<IInfoClient>(); services.AddSingleton<IInfoClient>(info);
                services.PostConfigure<Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions>("Bearer", o =>
                    o.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)));
            });
        });
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TrackfastEntregasDbContext>();
        await db.Database.EnsureDeletedAsync(); await db.Database.EnsureCreatedAsync();
        admin = Client("Administrador");
    }
    public async Task DisposeAsync() { admin.Dispose(); await factory.DisposeAsync(); }

    [Fact]
    public async Task CicloCompletoMantieneHistorialEstadisticasYPrivacidad()
    {
        // Arrange
        var id = await Asignar();
        using var courier = Client("Repartidor");
        // Act
        using var inicio = await courier.PatchAsJsonAsync($"/api/entregas/{id}/estado", new { estado = "En progreso" });
        using var incidente = await courier.PostAsJsonAsync($"/api/entregas/{id}/incidencias", new { tipo = "Tráfico", observaciones = "Dato privado" });
        using var contexto = await courier.GetAsync($"/api/entregas/{id}/contexto");
        using var confirmada = await courier.PostAsJsonAsync($"/api/entregas/{id}/confirmar", new { codigo = "CLIENTE12345" });
        var informe = await admin.GetFromJsonAsync<JsonElement>("/api/entregas/informe");
        var entrega = await admin.GetFromJsonAsync<JsonElement>($"/api/entregas/{id}");
        // Assert
        Assert.Equal(HttpStatusCode.OK, inicio.StatusCode);
        Assert.Equal(HttpStatusCode.Created, incidente.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contexto.StatusCode);
        Assert.Contains("Retrasada", await contexto.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, confirmada.StatusCode);
        Assert.Equal("Completada", entrega.GetProperty("estado").GetString());
        Assert.Equal(1, informe.GetProperty("entregadas").GetInt32());
        Assert.Equal(0, informe.GetProperty("pendientes").GetInt32());
        Assert.True(info.Verificado);
    }

    [Theory]
    [InlineData("", 401)]
    [InlineData("Otro", 403)]
    public async Task RolesNoAutorizadosNoCreanRecorridos(string rol, int status)
    {
        // Arrange
        using var client = Client(rol);
        // Act
        using var response = await client.PostAsJsonAsync("/api/entregas/recorridos", new { idRepartidorRef = info.Repartidor });
        // Assert
        Assert.Equal(status, (int)response.StatusCode);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(10, true)]
    public async Task CapacidadYPaqueteUnicoSeAplicanConPersistenciaReal(int capacidad, bool mismoPaquete)
    {
        // Arrange
        info.Capacidad = capacidad;
        var id = await Asignar();
        var entrega = await admin.GetFromJsonAsync<JsonElement>($"/api/entregas/{id}");
        var recorrido = entrega.GetProperty("idRecorrido").GetGuid();
        // Act
        using var response = await admin.PostAsJsonAsync("/api/entregas", new { idRecorrido = recorrido,
            idPaqueteRef = mismoPaquete ? info.Paquete : Guid.NewGuid() });
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("", 400)]
    [InlineData("Desconocido", 400)]
    [InlineData("Completada", 400)]
    [InlineData("Retrasada", 409)]
    public async Task EstadoInvalidoNoModificaEntrega(string estado, int status)
    {
        // Arrange
        var id = await Asignar();
        // Act
        using var response = await admin.PatchAsJsonAsync($"/api/entregas/{id}/estado", new { estado });
        var entrega = await admin.GetFromJsonAsync<JsonElement>($"/api/entregas/{id}");
        // Assert
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal("Asignada", entrega.GetProperty("estado").GetString());
    }

    [Fact]
    public async Task EntregaAjenaNoSeConsultaNiModifica()
    {
        // Arrange
        var id = await Asignar();
        using var ajeno = Client("Repartidor", "EMP-OTRO");
        // Act
        using var consulta = await ajeno.GetAsync($"/api/entregas/{id}");
        using var cambio = await ajeno.PatchAsJsonAsync($"/api/entregas/{id}/estado", new { estado = "En progreso" });
        var lista = await ajeno.GetFromJsonAsync<JsonElement>("/api/entregas");
        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, consulta.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, cambio.StatusCode);
        Assert.Equal(0, lista.GetArrayLength());
    }

    [Fact]
    public async Task DosSolicitudesSimultaneasRespetanLaCapacidadDelRepartidor()
    {
        // Arrange
        info.Capacidad = 1;
        var recorrido = await CrearRecorrido();
        // Act
        var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => admin.PostAsJsonAsync("/api/entregas",
            new { idRecorrido = recorrido, idPaqueteRef = Guid.NewGuid() })));
        // Assert
        try
        {
            Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
            Assert.Equal(5, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        }
        finally { foreach (var response in responses) response.Dispose(); }
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 201)]
    public async Task PaginacionFueraDeLimitesEsRechazada(int pagina, int limite)
    {
        // Arrange
        var url = $"/api/entregas?pagina={pagina}&limite={limite}";
        // Act
        using var response = await admin.GetAsync(url);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Guid> CrearRecorrido()
    {
        using var response = await admin.PostAsJsonAsync("/api/entregas/recorridos", new { idRepartidorRef = info.Repartidor });
        response.EnsureSuccessStatusCode(); return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
    private async Task<Guid> Asignar()
    {
        var recorrido = await CrearRecorrido();
        using var response = await admin.PostAsJsonAsync("/api/entregas", new { idRecorrido = recorrido, idPaqueteRef = info.Paquete });
        response.EnsureSuccessStatusCode(); return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
    private HttpClient Client(string rol, string codigo = "EMP-1001")
    {
        var client = factory.CreateClient();
        if (rol.Length > 0)
        {
            var jwt = new JwtSecurityToken("trackfast", "trackfast-clients", [new Claim(ClaimTypes.Role, rol), new Claim("codigoEmpleado", codigo)],
                expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)), SecurityAlgorithms.HmacSha256));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
        }
        return client;
    }
    private sealed class Info : IInfoClient
    {
        public Guid Repartidor { get; } = Guid.NewGuid();
        public Guid Paquete { get; } = Guid.NewGuid();
        public Guid Cliente { get; } = Guid.NewGuid();
        public int Capacidad { get; set; } = 10;
        public bool Verificado { get; private set; }
        public Task<bool> VerificarCodigoClienteAsync(Guid cliente, string codigo, CancellationToken ct = default)
        { Verificado = cliente == Cliente && codigo == "CLIENTE12345"; return Task.FromResult(Verificado); }
        public Task<ClienteResumenDto?> ObtenerClienteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<ClienteResumenDto?>(new() { Id = id });
        public Task<PaqueteResumenDto?> ObtenerPaqueteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<PaqueteResumenDto?>(new() { Id = id, IdClienteRef = Cliente });
        public Task<RepartidorResumenDto?> ObtenerRepartidorAsync(Guid id, CancellationToken ct = default) => Task.FromResult<RepartidorResumenDto?>(new() { Id = id, Disponible = true, CapacidadMaxima = Capacidad, CodigoEmpleado = "EMP-1001" });
        public Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoAsync(string codigo, CancellationToken ct = default) =>
            ObtenerRepartidorAsync(codigo == "EMP-1001" ? Repartidor : Guid.NewGuid(), ct);
    }
}
