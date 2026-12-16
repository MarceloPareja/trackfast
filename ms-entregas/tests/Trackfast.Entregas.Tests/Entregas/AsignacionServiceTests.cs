using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public sealed class AsignacionServiceTests
{
    [Theory]
    [InlineData(2, false)]
    [InlineData(0, true)]
    public async Task CapacidadODuplicadoImpidenAsignacion(int activas, bool duplicado)
    {
        // Arrange
        var repository = new EntregasFake { Activas = activas, Duplicado = duplicado };
        var service = new EntregaService(repository, new RecorridosFake(), new InfoFake(false, false), new ActorFake());
        // Act
        var error = await Record.ExceptionAsync(() => service.CrearAsync(new() { IdRecorrido = Guid.NewGuid(), IdPaqueteRef = Guid.NewGuid() }));
        // Assert
        Assert.IsType<ReglaNegocioException>(error);
        Assert.Equal(0, repository.Guardados);
    }

    [Fact]
    public async Task AsignacionValidaRegistraEstadoInicialYCodigoNoPredecible()
    {
        // Arrange
        var repository = new EntregasFake();
        var service = new EntregaService(repository, new RecorridosFake(), new InfoFake(false, false), new ActorFake());
        // Act
        var resultado = await service.CrearAsync(new() { IdRecorrido = Guid.NewGuid(), IdPaqueteRef = Guid.NewGuid() });
        // Assert
        Assert.Equal("Asignada", resultado.Estado);
        Assert.Equal(64, resultado.CodigoRastreo.Length);
        Assert.NotNull(repository.Creada);
        Assert.Single(repository.Creada.Estados);
        Assert.Equal(1, repository.Guardados);
    }

    [Fact]
    public async Task ClienteDePaqueteNoSeSustituyeDuranteAsignacion()
    {
        // Arrange
        var repository = new EntregasFake();
        var service = new EntregaService(repository, new RecorridosFake(), new InfoFake(false, false), new ActorFake());
        // Act
        var error = await Record.ExceptionAsync(() => service.CrearAsync(new() { IdRecorrido = Guid.NewGuid(), IdPaqueteRef = Guid.NewGuid(), IdClienteRef = Guid.NewGuid() }));
        // Assert
        Assert.IsType<SolicitudInvalidaException>(error);
        Assert.Equal(0, repository.Guardados);
    }

    [Theory]
    [InlineData(true, false, 404)]
    [InlineData(false, true, 409)]
    public async Task AsignacionInvalidaNoPersisteEntrega(bool paqueteAusente, bool noDisponible, int estado)
    {
        // Arrange
        var repository = new EntregasFake();
        var service = new EntregaService(repository, new RecorridosFake(), new InfoFake(paqueteAusente, noDisponible), new ActorFake());
        var dto = new CrearEntregaDto { IdRecorrido = Guid.NewGuid(), IdPaqueteRef = Guid.NewGuid() };
        // Act
        var error = await Assert.ThrowsAnyAsync<TrackfastException>(() => service.CrearAsync(dto));
        // Assert
        Assert.Equal(estado, error.StatusCode);
        Assert.Equal(0, repository.Guardados);
    }

    private sealed class ActorFake : IActorEntrega { public bool EsAdministrador => true; public string CodigoEmpleado => "EMP-001"; }
    private sealed class InfoFake(bool ausente, bool noDisponible) : IInfoClient
    {
        public Task<bool> VerificarCodigoClienteAsync(Guid cliente, string codigo, CancellationToken ct = default) => Task.FromResult(codigo == "CLIENTE12345");
        public Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoAsync(string codigo, CancellationToken ct = default) => Task.FromResult<RepartidorResumenDto?>(new() { CodigoEmpleado = codigo });
        public Task<ClienteResumenDto?> ObtenerClienteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<ClienteResumenDto?>(new() { Id = id });
        public Task<PaqueteResumenDto?> ObtenerPaqueteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<PaqueteResumenDto?>(ausente ? null : new() { Id = id });
        public Task<RepartidorResumenDto?> ObtenerRepartidorAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult<RepartidorResumenDto?>(new() { Id = id, Disponible = !noDisponible, CapacidadMaxima = 2 });
    }
    private sealed class EntregasFake : IEntregaRepository
    {
        public int Activas { get; set; }
        public bool Duplicado { get; set; }
        public Entrega? Creada { get; private set; }
        public int Guardados { get; private set; }
        public Task<int> PendientesAntesAsync(Entrega entrega, CancellationToken ct = default) => Task.FromResult(0);
        public Task<ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken ct = default) => Task.FromResult(new ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto());
        public Task<Entrega?> ObtenerPorRastreoAsync(string codigo, CancellationToken ct = default) => Task.FromResult<Entrega?>(null);
        public Task<IReadOnlyList<Entrega>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<Entrega>>([]);
        public Task<int> ContarActivasAsync(Guid repartidor, CancellationToken ct = default) => Task.FromResult(Activas);
        public Task<bool> PaqueteAsignadoAsync(Guid paquete, CancellationToken ct = default) => Task.FromResult(Duplicado);
        public Task<T> ConBloqueoAsignacionAsync<T>(Guid repartidor, Func<Task<T>> operacion, CancellationToken ct = default) => operacion();
        public Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Entrega?>(null);
        public Task AgregarAsync(Entrega entrega, CancellationToken ct = default) { Creada = entrega; return Task.CompletedTask; }
        public Task AgregarEstadoPaqueteAsync(EstadoPaquete estado, CancellationToken ct = default) => Task.CompletedTask;
        public Task GuardarAsync(CancellationToken ct = default) { Guardados++; return Task.CompletedTask; }
    }
    private sealed class RecorridosFake : IRecorridoRepository
    {
        public Task<Recorrido?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Recorrido?>(new() { Id = id, IdRepartidorRef = Guid.NewGuid() });
        public Task<IReadOnlyList<Recorrido>> ObtenerAsync(Guid? id, DateOnly? fecha, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<Recorrido>>([]);
        public Task AgregarAsync(Recorrido recorrido, CancellationToken ct = default) => Task.CompletedTask;
        public Task EliminarAsync(Recorrido recorrido, CancellationToken ct = default) => Task.CompletedTask;
        public Task GuardarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }
}
