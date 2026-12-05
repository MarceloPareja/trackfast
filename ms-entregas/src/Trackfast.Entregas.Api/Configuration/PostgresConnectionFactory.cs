using Npgsql;

namespace ec.edu.espe.trackfast.Configuration;

/// <summary>
/// Resuelve la cadena de conexión de PostgreSQL con este orden de prioridad:
/// ConnectionStrings:Postgres, variables POSTGRES_* y sección Postgres del perfil.
/// </summary>
public static class PostgresConnectionFactory
{
    public static string? Resolve(IConfiguration configuration)
    {
        var directa = configuration.GetConnectionString("Postgres");
        if (!string.IsNullOrWhiteSpace(directa))
        {
            return directa;
        }

        var seccion = configuration.GetSection("Postgres");
        var host = PrimeroNoVacio(configuration["POSTGRES_HOST"], seccion["Host"]);
        if (string.IsNullOrWhiteSpace(host))
        {
            return null;
        }

        var constructor = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = ParsearPuerto(PrimeroNoVacio(configuration["POSTGRES_PORT"], seccion["Port"])),
            Database = PrimeroNoVacio(configuration["POSTGRES_DB"], seccion["Database"], "trackfast_entregas"),
            Username = PrimeroNoVacio(configuration["POSTGRES_USER"], seccion["Username"], "trackfast"),
            Password = PrimeroNoVacio(configuration["POSTGRES_PASSWORD"], seccion["Password"]),
            SslMode = ParsearSslMode(PrimeroNoVacio(
                configuration["POSTGRES_SSL_MODE"], seccion["SslMode"]))
        };

        return constructor.ConnectionString;
    }

    private static string PrimeroNoVacio(params string?[] valores) =>
        valores.FirstOrDefault(valor => !string.IsNullOrWhiteSpace(valor)) ?? string.Empty;

    private static int ParsearPuerto(string valor) =>
        int.TryParse(valor, out var puerto) && puerto > 0 ? puerto : 5432;

    private static SslMode ParsearSslMode(string valor) =>
        Enum.TryParse<SslMode>(valor, ignoreCase: true, out var modo) ? modo : SslMode.Prefer;
}
