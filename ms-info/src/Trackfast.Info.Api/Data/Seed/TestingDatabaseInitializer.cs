using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace ec.edu.espe.trackfast.Data.Seed;

/// <summary>
/// Carga el script completo de datos de prueba cuando el perfil es Testing.
/// El script es destructivo: elimina y recrea las tablas antes de insertar
/// los datos, por lo que solo se ejecuta en el entorno de pruebas.
/// </summary>
public static class TestingDatabaseInitializer
{
    private const string NombreRecurso = "Trackfast.Info.Api.Data.Seed.seed_postgres.sql";

    public static async Task InitializeAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TrackfastInfoDbContext>();
        var connectionString = context.Database.GetConnectionString();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            logger.LogWarning(
                "No hay cadena de conexión de PostgreSQL configurada; no se cargarán los datos de Testing.");
            return;
        }

        var script = await CargarScriptAsync(cancellationToken);

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(script, connection)
        {
            CommandTimeout = 120
        };
        await command.ExecuteNonQueryAsync(cancellationToken);

        var totalClientes = await context.Clientes.CountAsync(cancellationToken);
        logger.LogInformation(
            "Datos de Testing cargados correctamente. Clientes disponibles: {TotalClientes}.",
            totalClientes);
    }

    private static async Task<string> CargarScriptAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        await using var stream = assembly.GetManifestResourceStream(NombreRecurso)
            ?? throw new InvalidOperationException(
                $"No se encontró el recurso embebido '{NombreRecurso}'.");
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(cancellationToken);
    }
}
