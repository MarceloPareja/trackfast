using System.Linq.Expressions;
using ec.edu.espe.trackfast.DTOs;
using ec.edu.espe.trackfast.Exceptions;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using ec.edu.espe.trackfast.Services;

namespace ec.edu.espe.trackfast.Tests;

public sealed class MaestrosServiceTests
{
    [Fact]
    public async Task NormalizaRepartidorYConservaSuIdentidadAlActualizar()
    {
        // Arrange
        var repository = new Store();
        var service = new RepartidorService(repository);
        var entrada = Entrada();
        // Act
        var creado = await service.GuardarAsync(null, entrada, default);
        entrada.Nombres = "Nombre actualizado";
        var actualizado = await service.GuardarAsync(creado.Id, entrada, default);
        // Assert
        Assert.Equal(creado.Id, actualizado.Id);
        Assert.Equal("Nombre actualizado", actualizado.Nombres);
        Assert.Equal("luis@example.com", actualizado.Correo);
        Assert.Equal("0991234567", actualizado.Celular);
        Assert.Single(repository.Items);
    }

    [Theory]
    [InlineData("cedula")]
    [InlineData("correo")]
    [InlineData("telefono")]
    [InlineData("codigo")]
    public async Task DuplicadosNoSeGuardan(string campo)
    {
        // Arrange
        var repository = new Store();
        var service = new RepartidorService(repository);
        var entrada = Entrada();
        repository.Items.Add(new Repartidor { Id = Guid.NewGuid(), Cedula = campo == "cedula" ? entrada.Cedula : "otra",
            Correo = campo == "correo" ? "luis@example.com" : "otro", Celular = campo == "telefono" ? "+593991234567" : "otro",
            CodigoEmpleado = campo == "codigo" ? entrada.CodigoEmpleado : "otro" });
        // Act
        var error = await Record.ExceptionAsync(() => service.GuardarAsync(null, entrada, default));
        // Assert
        Assert.IsType<ReglaNegocioException>(error);
        Assert.Equal(0, repository.Guardados);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public async Task CapacidadFueraDeRangoNoSeGuarda(int capacidad)
    {
        // Arrange
        var repository = new Store(); var service = new RepartidorService(repository);
        var entrada = Entrada(); entrada.CapacidadMaxima = capacidad;
        // Act
        var error = await Record.ExceptionAsync(() => service.GuardarAsync(null, entrada, default));
        // Assert
        Assert.IsType<SolicitudInvalidaException>(error);
        Assert.Empty(repository.Items);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 201)]
    [InlineData(1, 0)]
    public async Task PaginacionInvalidaNoConsultaPersistencia(int pagina, int limite)
    {
        // Arrange
        var repository = new Store(); var service = new RepartidorService(repository);
        // Act
        var error = await Record.ExceptionAsync(() => service.ListarAsync(pagina, limite, default));
        // Assert
        Assert.IsType<SolicitudInvalidaException>(error);
        Assert.Equal(0, repository.Consultas);
    }

    [Fact]
    public async Task EliminarInexistenteNoConfirmaExito()
    {
        // Arrange
        var repository = new Store(); var service = new RepartidorService(repository);
        // Act
        var error = await Record.ExceptionAsync(() => service.EliminarAsync(Guid.NewGuid(), default));
        // Assert
        Assert.IsType<DatoMaestroNoEncontradoException>(error);
        Assert.Equal(0, repository.Guardados);
    }

    private static RepartidorEntrada Entrada() => new() { Cedula = "0923456784", Nombres = " Luis ", Apellidos = "Mora",
        Correo = "LUIS@EXAMPLE.COM", Celular = "+593991234567", CodigoEmpleado = "EMP-002", CapacidadMaxima = 10, Disponible = true };

    private sealed class Store : IDatosMaestrosRepository<Repartidor>
    {
        public List<Repartidor> Items { get; } = [];
        public int Guardados { get; private set; }
        public int Consultas { get; private set; }
        public Task<Repartidor?> BuscarAsync(Expression<Func<Repartidor, bool>> filtro, CancellationToken ct) => Task.FromResult(Items.FirstOrDefault(filtro.Compile()));
        public Task<bool> ExisteAsync(Expression<Func<Repartidor, bool>> filtro, CancellationToken ct) => Task.FromResult(Items.Any(filtro.Compile()));
        public Task<IReadOnlyList<Repartidor>> ListarAsync(int pagina, int limite, CancellationToken ct) { Consultas++; return Task.FromResult<IReadOnlyList<Repartidor>>(Items); }
        public void Agregar(Repartidor item) => Items.Add(item);
        public void Eliminar(Repartidor item) => Items.Remove(item);
        public Task GuardarAsync(CancellationToken ct) { Guardados++; return Task.CompletedTask; }
    }
}
