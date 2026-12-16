using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ec.edu.espe.trackfast.Tests.Clientes;

[Collection(nameof(ClienteApiCollection))]
public sealed class ClienteApiTests(ClienteApiFixture database) : IAsyncLifetime
{
    private const string Ruta = "/api/informacion/clientes";
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SeedTestingData"] = "false"
                    , ["Jwt:Key"] = TestIdentity.Key
                }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TrackfastInfoDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<TrackfastInfoDbContext>>();
                services.AddDbContext<TrackfastInfoDbContext>(options => options.UseNpgsql(database.ConnectionString));
            });
        });

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TrackfastInfoDbContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        TestIdentity.Autorizar(_client);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task CrudCompletoConservaDatosYNoExponeElCodigoEnConsultas()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var solicitud = SolicitudValida();
        // Act
        using var respuestaCreacion = await _client.PostAsJsonAsync(Ruta, solicitud);
        // Assert
        Assert.Equal(HttpStatusCode.Created, respuestaCreacion.StatusCode);
        var creado = (await respuestaCreacion.Content.ReadFromJsonAsync<ClienteCreadoDto>())!;
        Assert.NotEqual(Guid.Empty, creado.Id);
        Assert.Matches("^[A-Z0-9]{12}$", creado.CodVerificacion);
        Assert.EndsWith($"{Ruta}/{creado.Id}", respuestaCreacion.Headers.Location?.ToString());

        using var porId = await _client.GetAsync(respuestaCreacion.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, porId.StatusCode);
        using var json = JsonDocument.Parse(await porId.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.TryGetProperty("codVerificacion", out _));
        Assert.False(json.RootElement.TryGetProperty("codIdentificacion", out _));

        var porCedula = await _client.GetFromJsonAsync<ClienteDto>($"{Ruta}/{solicitud.Cedula}");
        Assert.Equal(creado.Id, porCedula!.Id);
        var todos = await _client.GetFromJsonAsync<ClienteDto[]>(Ruta);
        Assert.Single(todos!);

        using var actualizado = await _client.PatchAsJsonAsync($"{Ruta}/{creado.Id}", new { nombres = "Nombre actualizado" });
        Assert.Equal(HttpStatusCode.OK, actualizado.StatusCode);
        var datosActualizados = await actualizado.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.Equal("Nombre actualizado", datosActualizados!.Nombres);
        Assert.Equal(solicitud.Cedula, datosActualizados.Cedula);
        Assert.Equal(solicitud.DirLatitud, datosActualizados.DirLatitud);

        using var verificacion = await _client.PostAsJsonAsync($"{Ruta}/{creado.Id}/verificar", new { codigo = creado.CodVerificacion });
        Assert.Equal(HttpStatusCode.OK, verificacion.StatusCode);
        Assert.True((await verificacion.Content.ReadFromJsonAsync<ResultadoVerificacionDto>())!.Valido);

        using var eliminado = await _client.DeleteAsync($"{Ruta}/{creado.Id}");
        Assert.Equal(HttpStatusCode.NoContent, eliminado.StatusCode);
        using var inexistente = await _client.GetAsync($"{Ruta}/{creado.Id}");
        await ComprobarProblemaAsync(inexistente, HttpStatusCode.NotFound, "cliente.no_encontrado");
        Assert.Empty((await _client.GetFromJsonAsync<ClienteDto[]>(Ruta))!);
    }

    [Theory]
    [InlineData("cedula")]
    [InlineData("celular")]
    [InlineData("celularInternacional")]
    public async Task CrearRechazaDatosUnicosDuplicadosCon409(string campo)
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        await CrearAsync();
        var duplicado = SolicitudValida("0918765439", "0987654321");
        switch (campo)
        {
            case "cedula": duplicado.Cedula = "0923456784"; break;
            case "celular": duplicado.Celular = "0991234567"; break;
            case "celularInternacional": duplicado.Celular = "+593991234567"; break;
        }

        // Act
        using var respuesta = await _client.PostAsJsonAsync(Ruta, duplicado);
        var codigoEsperado = campo == "cedula"
            ? "cliente.cedula_duplicada"
            : "cliente.celular_duplicado";
        // Assert
        await ComprobarProblemaAsync(respuesta, HttpStatusCode.Conflict, codigoEsperado);
        Assert.Single((await _client.GetFromJsonAsync<ClienteDto[]>(Ruta))!);
    }

    [Theory]
    [InlineData("cedula")]
    [InlineData("nombres")]
    [InlineData("correo")]
    [InlineData("celular")]
    [InlineData("ubicacion")]
    public async Task CrearRechazaEntradasInvalidasCon400(string campo)
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var solicitud = SolicitudValida();
        switch (campo)
        {
            case "cedula": solicitud.Cedula = "0000000000"; break;
            case "nombres": solicitud.Nombres = " "; break;
            case "correo": solicitud.Correo = "correo-invalido"; break;
            case "celular": solicitud.Celular = "123"; break;
            case "ubicacion": solicitud.DirLatitud = 40m; break;
        }

        // Act
        using var respuesta = await _client.PostAsJsonAsync(Ruta, solicitud);
        // Assert
        await ComprobarProblemaAsync(respuesta, HttpStatusCode.BadRequest, "solicitud.invalida");
        Assert.Empty((await _client.GetFromJsonAsync<ClienteDto[]>(Ruta))!);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"nombres\":\" \"}")]
    [InlineData("{\"dirLatitud\":-2.1}")]
    [InlineData("{\"dirLatitud\":40,\"dirLongitud\":-79}")]
    public async Task PatchInvalidoNoModificaElCliente(string cuerpo)
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var creado = await CrearAsync();
        // Act
        using var respuesta = await _client.PatchAsync($"{Ruta}/{creado.Id}",
            new StringContent(cuerpo, Encoding.UTF8, "application/json"));
        // Assert
        await ComprobarProblemaAsync(respuesta, HttpStatusCode.BadRequest, "solicitud.invalida");
        var conservado = await _client.GetFromJsonAsync<ClienteDto>($"{Ruta}/{creado.Id}");
        Assert.Equal(creado.Nombres, conservado!.Nombres);
        Assert.Equal(creado.DirLatitud, conservado.DirLatitud);
    }

    [Fact]
    public async Task PatchRechazaCelularAjenoPeroPermiteElPropioEnOtroFormato()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var primero = await CrearAsync();
        var segundo = await CrearAsync(SolicitudValida("0918765439", "0987654321"));

        // Act
        using var duplicado = await _client.PatchAsJsonAsync($"{Ruta}/{segundo.Id}", new { celular = primero.Celular });
        // Assert
        await ComprobarProblemaAsync(duplicado, HttpStatusCode.Conflict, "cliente.celular_duplicado");

        using var propio = await _client.PatchAsJsonAsync($"{Ruta}/{primero.Id}", new { celular = "+593991234567" });
        Assert.Equal(HttpStatusCode.OK, propio.StatusCode);
        Assert.Equal("0991234567", (await propio.Content.ReadFromJsonAsync<ClienteDto>())!.Celular);

        var conservado = await _client.GetFromJsonAsync<ClienteDto>($"{Ruta}/{segundo.Id}");
        Assert.Equal(segundo.Celular, conservado!.Celular);
    }

    [Theory]
    [InlineData("consultar")]
    [InlineData("actualizar")]
    [InlineData("eliminar")]
    [InlineData("verificar")]
    public async Task OperacionesSobreIdInexistenteResponden404(string operacion)
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var ruta = $"{Ruta}/{Guid.NewGuid()}";
        using var respuesta = operacion switch
        {
        // Act
            "consultar" => await _client.GetAsync(ruta),
            "actualizar" => await _client.PatchAsJsonAsync(ruta, new { nombres = "Nuevo" }),
            "eliminar" => await _client.DeleteAsync(ruta),
            _ => await _client.PostAsJsonAsync(ruta + "/verificar", new { codigo = "ABCDEFGHIJKL" })
        };
        // Assert
        await ComprobarProblemaAsync(respuesta, HttpStatusCode.NotFound, "cliente.no_encontrado");
    }

    [Fact]
    public async Task ConsultarPorCedulaDistingueInexistenteDeInvalida()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        using var inexistente = await _client.GetAsync($"{Ruta}/0923456784");
        // Assert
        await ComprobarProblemaAsync(inexistente, HttpStatusCode.NotFound, "cliente.no_encontrado");
        using var invalida = await _client.GetAsync($"{Ruta}/0000000000");
        await ComprobarProblemaAsync(invalida, HttpStatusCode.BadRequest, "solicitud.invalida");
    }

    [Fact]
    public async Task CodigoIncorrectoDevuelveFalseYCodigoInvalidoDevuelve400()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        var creado = await CrearAsync();
        var incorrecto = creado.CodVerificacion == "ABCDEFGHIJKL" ? "MNOPQRSTUVWX" : "ABCDEFGHIJKL";
        // Act
        using var respuesta = await _client.PostAsJsonAsync($"{Ruta}/{creado.Id}/verificar", new { codigo = incorrecto });
        // Assert
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.False((await respuesta.Content.ReadFromJsonAsync<ResultadoVerificacionDto>())!.Valido);

        using var invalido = await _client.PostAsJsonAsync($"{Ruta}/{creado.Id}/verificar", new { codigo = "corto" });
        await ComprobarProblemaAsync(invalido, HttpStatusCode.BadRequest, "solicitud.invalida");
    }

    [Fact]
    public async Task CreacionesConcurrentesNoDuplicanLaCedulaNiProducen500()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        var respuestas = await Task.WhenAll(
            _client.PostAsJsonAsync(Ruta, SolicitudValida()),
            _client.PostAsJsonAsync(Ruta, SolicitudValida()));
        try
        {
        // Assert
            Assert.Single(respuestas, respuesta => respuesta.StatusCode == HttpStatusCode.Created);
            var conflicto = Assert.Single(respuestas, respuesta => respuesta.StatusCode == HttpStatusCode.Conflict);
            await ComprobarProblemaAsync(conflicto, HttpStatusCode.Conflict);
            Assert.Single((await _client.GetFromJsonAsync<ClienteDto[]>(Ruta))!);
        }
        finally
        {
            foreach (var respuesta in respuestas) respuesta.Dispose();
        }
    }

    [Fact]
    public async Task ServicioAplicaLaReglaDeNegocioSinDependerDelControlador()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        using var scope = _factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IClienteService>();
        // Act
        var primero = await service.CrearAsync(SolicitudValida());
        // Assert
        var conflicto = await Assert.ThrowsAsync<CedulaDuplicadaException>(() => service.CrearAsync(SolicitudValida()));
        Assert.Contains("cédula", conflicto.Message);
        Assert.Equal(primero.Id, Assert.Single(await service.ObtenerTodosAsync()).Id);

        var invalido = SolicitudValida("0918765439", "0987654321");
        invalido.DirLatitud = 40;
        await Assert.ThrowsAsync<SolicitudInvalidaException>(() => service.CrearAsync(invalido));
        await Assert.ThrowsAsync<ClienteNoEncontradoException>(() => service.ObtenerPorIdAsync(Guid.NewGuid()));
    }

    private async Task<ClienteCreadoDto> CrearAsync(CrearClienteDto? dto = null)
    {
        using var respuesta = await _client.PostAsJsonAsync(Ruta, dto ?? SolicitudValida());
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return (await respuesta.Content.ReadFromJsonAsync<ClienteCreadoDto>())!;
    }

    private static CrearClienteDto SolicitudValida(string cedula = "0923456784", string celular = "0991234567") => new()
    {
        Cedula = cedula,
        Nombres = "Valentina",
        Apellidos = "Mora Cedeño",
        Correo = "valentina.mora@example.com",
        Celular = celular,
        Direccion = "Dirección de prueba en Guayaquil",
        DirLatitud = -2.1456m,
        DirLongitud = -79.8923m
    };

    private static async Task ComprobarProblemaAsync(
        HttpResponseMessage respuesta,
        HttpStatusCode esperado,
        string? codigoEsperado = null)
    {
        Assert.Equal(esperado, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        using var problema = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal((int)esperado, problema.RootElement.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(problema.RootElement.GetProperty("title").GetString()));
        if (codigoEsperado is not null)
        {
            Assert.Equal(codigoEsperado, problema.RootElement.GetProperty("codigo").GetString());
        }
    }
}
