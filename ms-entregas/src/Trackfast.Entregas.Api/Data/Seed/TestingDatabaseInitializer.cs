using ec.edu.espe.trackfast.Data;
using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;

namespace ec.edu.espe.trackfast.Data.Seed;

/// <summary>
/// Carga un recorrido con entregas, estados e incidencias para el perfil
/// Testing. Las referencias a repartidor, cliente y paquete son lógicas: sus
/// datos maestros viven en ms-info.
/// </summary>
public static class TestingDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TrackfastEntregasDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (await context.Recorridos.AnyAsync())
        {
            logger.LogInformation("La base de entregas ya contiene recorridos; no se vuelve a sembrar.");
            return;
        }

        var ahora = DateTime.UtcNow;
        var idRepartidor = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var idCliente = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var idPaquete = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var idRecorrido = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var idEntrega = Guid.Parse("55555555-5555-5555-5555-555555555555");

        var recorrido = new Recorrido
        {
            Id = idRecorrido,
            IdRepartidorRef = idRepartidor,
            Fecha = DateOnly.FromDateTime(ahora),
            Observaciones = "Recorrido de prueba.",
            Creado = ahora
        };

        var entrega = new Entrega
        {
            Id = idEntrega,
            IdRecorrido = idRecorrido,
            IdPaqueteRef = idPaquete,
            IdClienteRef = idCliente,
            Estado = EstadosEntrega.EnProgreso,
            Asignada = ahora.AddMinutes(-30),
            Inicio = ahora.AddMinutes(-10),
            CodigoConfirmacion = "PRUEBA123456"
        };

        entrega.Estados.Add(new EstadoEntrega
        {
            Id = Guid.NewGuid(),
            IdEntrega = idEntrega,
            EstadoAnterior = EstadosEntrega.Asignada,
            EstadoNuevo = EstadosEntrega.Asignada,
            Ocurrido = ahora.AddMinutes(-30)
        });
        entrega.Estados.Add(new EstadoEntrega
        {
            Id = Guid.NewGuid(),
            IdEntrega = idEntrega,
            EstadoAnterior = EstadosEntrega.Asignada,
            EstadoNuevo = EstadosEntrega.EnProgreso,
            Ocurrido = ahora.AddMinutes(-10)
        });

        entrega.Incidencias.Add(new Incidencia
        {
            Id = Guid.NewGuid(),
            IdEntrega = idEntrega,
            Tipo = "Congestión vehicular",
            Observaciones = "Tráfico intenso en la avenida principal.",
            Reportada = ahora.AddMinutes(-5)
        });

        recorrido.Entregas.Add(entrega);

        context.Recorridos.Add(recorrido);
        context.EstadosPaquete.AddRange(
            new EstadoPaquete
            {
                Id = Guid.NewGuid(),
                IdPaqueteRef = idPaquete,
                IdEntregaRef = idEntrega,
                EstadoAnterior = "Pendiente",
                EstadoNuevo = "Pendiente",
                Ocurrido = ahora.AddMinutes(-30)
            },
            new EstadoPaquete
            {
                Id = Guid.NewGuid(),
                IdPaqueteRef = idPaquete,
                IdEntregaRef = idEntrega,
                EstadoAnterior = "Pendiente",
                EstadoNuevo = "En distribución",
                Ocurrido = ahora.AddMinutes(-10)
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Datos de prueba de entregas cargados.");
    }
}
