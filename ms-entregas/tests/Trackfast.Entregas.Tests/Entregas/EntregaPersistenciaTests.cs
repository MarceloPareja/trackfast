using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using ec.edu.espe.trackfast.Repositories;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace ec.edu.espe.trackfast.Tests.Entregas;

public sealed class EntregaPersistenciaTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:16-alpine").Build();
    private DbContextOptions<TrackfastEntregasDbContext> options = null!;
    public async Task InitializeAsync()
    {
        await database.StartAsync();
        options = new DbContextOptionsBuilder<TrackfastEntregasDbContext>().UseNpgsql(database.GetConnectionString()).Options;
        await using var db = new TrackfastEntregasDbContext(options);
        await db.Database.EnsureCreatedAsync();
    }
    public async Task DisposeAsync() => await database.DisposeAsync();

    [Fact]
    public async Task AgregarHistorialEIncidenciaNoIntentaActualizarFilasInexistentes()
    {
        // Arrange
        var id = await Sembrar();
        await using var db = new TrackfastEntregasDbContext(options);
        var repository = new EntregaRepository(db);
        var entrega = (await repository.ObtenerPorIdAsync(id))!;
        // Act
        entrega.Estado = "En progreso";
        entrega.Estados.Add(new() { Id = Guid.NewGuid(), IdEntrega = id, EstadoAnterior = "Asignada", EstadoNuevo = "En progreso", Ocurrido = DateTime.UtcNow });
        entrega.Incidencias.Add(new() { Id = Guid.NewGuid(), IdEntrega = id, Tipo = "Tráfico", Reportada = DateTime.UtcNow });
        await repository.GuardarAsync();
        // Assert
        await using var lectura = new TrackfastEntregasDbContext(options);
        Assert.Single(await lectura.EstadosEntrega.ToListAsync());
        Assert.Single(await lectura.Incidencias.ToListAsync());
        Assert.Equal("En progreso", (await lectura.Entregas.SingleAsync()).Estado);
    }

    [Fact]
    public async Task IncidenciaConcurrenteNoSeAgregaDespuesDeFinalizarEntrega()
    {
        // Arrange
        var id = await Sembrar();
        await using var primero = new TrackfastEntregasDbContext(options);
        await using var segundo = new TrackfastEntregasDbContext(options);
        var a = await primero.Entregas.SingleAsync(x => x.Id == id);
        var b = await segundo.Entregas.SingleAsync(x => x.Id == id);
        a.Estado = "Completada";
        await primero.SaveChangesAsync();
        b.Incidencias.Add(new() { Id = Guid.NewGuid(), IdEntrega = id, Tipo = "Llegó tarde", Reportada = DateTime.UtcNow });
        // Act
        var error = await Record.ExceptionAsync(() => new EntregaRepository(segundo).GuardarAsync());
        // Assert
        Assert.IsType<ec.edu.espe.trackfast.Exceptions.ReglaNegocioException>(error);
        await using var lectura = new TrackfastEntregasDbContext(options);
        Assert.Empty(await lectura.Incidencias.ToListAsync());
    }

    [Fact]
    public async Task EscrituraObsoletaNoSobrescribeEstadoDeOtraSolicitud()
    {
        // Arrange
        var id = await Sembrar();
        await using var primero = new TrackfastEntregasDbContext(options);
        await using var segundo = new TrackfastEntregasDbContext(options);
        var a = await primero.Entregas.SingleAsync(x => x.Id == id);
        var b = await segundo.Entregas.SingleAsync(x => x.Id == id);
        a.Estado = "Cancelada"; b.Estado = "En progreso";
        await primero.SaveChangesAsync();
        // Act
        var error = await Record.ExceptionAsync(() => new EntregaRepository(segundo).GuardarAsync());
        // Assert
        Assert.IsType<ec.edu.espe.trackfast.Exceptions.ReglaNegocioException>(error);
        await using var lectura = new TrackfastEntregasDbContext(options);
        Assert.Equal("Cancelada", (await lectura.Entregas.SingleAsync()).Estado);
    }

    [Fact]
    public async Task PaqueteNoPuedeAsignarseDosVecesAunqueLasSolicitudesSeanConcurrentes()
    {
        // Arrange
        var id = await Sembrar();
        await using var db = new TrackfastEntregasDbContext(options);
        var original = await db.Entregas.SingleAsync(x => x.Id == id);
        db.Entregas.Add(new() { Id = Guid.NewGuid(), IdRecorrido = original.IdRecorrido,
            IdPaqueteRef = original.IdPaqueteRef, Estado = "Asignada", Asignada = DateTime.UtcNow,
            CodigoConfirmacion = "OTRO12345678", CodigoRastreo = new string('B',64) });
        // Act
        var error = await Record.ExceptionAsync(() => new EntregaRepository(db).GuardarAsync());
        // Assert
        Assert.IsType<ec.edu.espe.trackfast.Exceptions.ReglaNegocioException>(error);
    }

    private async Task<Guid> Sembrar()
    {
        await using var db = new TrackfastEntregasDbContext(options);
        var recorrido = new Recorrido { Id = Guid.NewGuid(), IdRepartidorRef = Guid.NewGuid(), Fecha = DateOnly.FromDateTime(DateTime.UtcNow), Creado = DateTime.UtcNow };
        var entrega = new Entrega { Id = Guid.NewGuid(), IdRecorrido = recorrido.Id, IdPaqueteRef = Guid.NewGuid(),
            Estado = "Asignada", Asignada = DateTime.UtcNow, CodigoConfirmacion = "TEST12345678", CodigoRastreo = new string('A',64) };
        db.Recorridos.Add(recorrido); db.Entregas.Add(entrega); await db.SaveChangesAsync(); return entrega.Id;
    }
}
