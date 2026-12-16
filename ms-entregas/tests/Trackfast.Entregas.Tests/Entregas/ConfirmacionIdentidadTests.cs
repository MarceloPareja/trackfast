using ec.edu.espe.trackfast.Clients;
using ec.edu.espe.trackfast.DTOs.Entregas.Entrada;
using ec.edu.espe.trackfast.DTOs.Integracion.Info;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public sealed class ConfirmacionIdentidadTests
{
    [Fact]
    public async Task CambioDeEstadoNoPermiteOmitirElQR()
    {
        // Arrange
        var repository = new Repository();
        repository.Entrega.Recorrido = new Recorrido { IdRepartidorRef = Guid.NewGuid() };
        var service = new EntregaService(repository, new Recorridos(), new Info(), new Actor());
        // Act
        var error = await Record.ExceptionAsync(() => service.CambiarEstadoAsync(repository.Entrega.Id,
            new CambiarEstadoEntregaDto { Estado = "Completada" }));
        // Assert
        Assert.IsType<SolicitudInvalidaException>(error);
        Assert.Equal(0, repository.Guardados);
    }

    [Fact]
    public async Task RepartidorNoPuedeIrHaciaDosClientesSimultaneamente()
    {
        // Arrange
        var repository = new Repository { OtraEnProgreso = true };
        repository.Entrega.Estado = "Asignada";
        repository.Entrega.Recorrido = new Recorrido { IdRepartidorRef = Guid.NewGuid() };
        var service = new EntregaService(repository, new Recorridos(), new Info(), new Actor());
        // Act
        var error = await Record.ExceptionAsync(() => service.CambiarEstadoAsync(repository.Entrega.Id,
            new CambiarEstadoEntregaDto { Estado = "En progreso" }));
        // Assert
        Assert.IsType<ReglaNegocioException>(error);
        Assert.Equal("Asignada", repository.Entrega.Estado);
        Assert.Equal(0, repository.Guardados);
    }

    [Fact]
    public async Task QRDelClienteConfirmaEntregaAsignada()
    {
        // Arrange
        var repository = new Repository();
        var service = new EntregaService(repository, new Recorridos(), new Info(), new Actor());
        // Act
        var resultado = await service.ConfirmarAsync(repository.Entrega.Id, new ConfirmarEntregaDto { Codigo = "CLIENTE12345" });
        // Assert
        Assert.Equal("Completada", resultado.Estado);
        Assert.Equal(1, repository.Guardados);
    }

    [Fact]
    public async Task CodigoInternoDeEntregaNoSustituyeLaIdentidadDelCliente()
    {
        // Arrange
        var repository = new Repository();
        var service = new EntregaService(repository, new Recorridos(), new Info(), new Actor());
        // Act
        var error = await Assert.ThrowsAsync<CodigoConfirmacionInvalidoException>(() =>
            service.ConfirmarAsync(repository.Entrega.Id, new ConfirmarEntregaDto { Codigo = repository.Entrega.CodigoConfirmacion }));
        // Assert
        Assert.Equal(400, error.StatusCode);
        Assert.Equal(0, repository.Guardados);
        Assert.Equal("En progreso", repository.Entrega.Estado);
    }

    private sealed class Actor : IActorEntrega { public bool EsAdministrador => true; public string CodigoEmpleado => ""; }
    private sealed class Info : IInfoClient
    {
        public Task<bool> VerificarCodigoClienteAsync(Guid cliente, string codigo, CancellationToken ct = default) => Task.FromResult(codigo == "CLIENTE12345");
        public Task<RepartidorResumenDto?> ObtenerRepartidorPorCodigoAsync(string codigo, CancellationToken ct = default) => Task.FromResult<RepartidorResumenDto?>(null);
        public Task<ClienteResumenDto?> ObtenerClienteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<ClienteResumenDto?>(null);
        public Task<PaqueteResumenDto?> ObtenerPaqueteAsync(Guid id, CancellationToken ct = default) => Task.FromResult<PaqueteResumenDto?>(null);
        public Task<RepartidorResumenDto?> ObtenerRepartidorAsync(Guid id, CancellationToken ct = default) => Task.FromResult<RepartidorResumenDto?>(null);
    }
    private sealed class Recorridos : IRecorridoRepository
    {
        public Task<Recorrido?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Recorrido?>(null);
        public Task<IReadOnlyList<Recorrido>> ObtenerAsync(Guid? id, DateOnly? fecha, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<Recorrido>>([]);
        public Task AgregarAsync(Recorrido recorrido, CancellationToken ct = default) => Task.CompletedTask;
        public Task EliminarAsync(Recorrido recorrido, CancellationToken ct = default) => Task.CompletedTask;
        public Task GuardarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }
    private sealed class Repository : IEntregaRepository
    {
        public bool OtraEnProgreso { get; set; }
        public Entrega Entrega { get; } = new() { Id = Guid.NewGuid(), IdClienteRef = Guid.NewGuid(), Estado = "En progreso", CodigoConfirmacion = "INTERNO12345" };
        public int Guardados { get; private set; }
        public Task<Entrega?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Entrega?>(Entrega);
        public Task<Entrega?> ObtenerPorRastreoAsync(string codigo, CancellationToken ct = default) => Task.FromResult<Entrega?>(Entrega);
        public Task<IReadOnlyList<Entrega>> ListarAsync(Guid? repartidor, string? estado, int pagina, int limite, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<Entrega>>(OtraEnProgreso ? [new Entrega { Id = Guid.NewGuid(), Estado = "En progreso" }] : []);
        public Task<int> ContarActivasAsync(Guid repartidor, CancellationToken ct = default) => Task.FromResult(0);
        public Task<int> PendientesAntesAsync(Entrega entrega, CancellationToken ct = default) => Task.FromResult(0);
        public Task<ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto> ResumenAsync(Guid? repartidor, CancellationToken ct = default) => Task.FromResult(new ec.edu.espe.trackfast.DTOs.Entregas.Salida.ResumenEntregasDto());
        public Task<bool> PaqueteAsignadoAsync(Guid paquete, CancellationToken ct = default) => Task.FromResult(false);
        public Task<T> ConBloqueoAsignacionAsync<T>(Guid repartidor, Func<Task<T>> operacion, CancellationToken ct = default) => operacion();
        public Task AgregarAsync(Entrega entrega, CancellationToken ct = default) => Task.CompletedTask;
        public Task AgregarEstadoPaqueteAsync(EstadoPaquete estado, CancellationToken ct = default) => Task.CompletedTask;
        public Task GuardarAsync(CancellationToken ct = default) { Guardados++; return Task.CompletedTask; }
    }
}
