using ec.edu.espe.trackfast.Configuration;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace ec.edu.espe.trackfast.Tests.Configuration;

public sealed class PostgresConnectionFactoryTests
{
    [Fact]
    public void PriorizaLaCadenaDeConexionDirecta()
    {
        // Arrange
        var configuration = CrearConfiguracion(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Postgres"] = "Host=directo;Port=5433;Database=directa;Username=usuario;Password=clave",
            ["POSTGRES_HOST"] = "entorno",
            ["Postgres:Host"] = "perfil"
        });

        // Act
        var cadena = PostgresConnectionFactory.Resolve(configuration);

        // Assert
        Assert.Equal(
            "Host=directo;Port=5433;Database=directa;Username=usuario;Password=clave",
            cadena);
    }

    [Fact]
    public void LasVariablesDeEntornoTienenPrioridadSobreLaSeccion()
    {
        // Arrange
        var configuration = CrearConfiguracion(new Dictionary<string, string?>
        {
            ["POSTGRES_HOST"] = "postgres-docker",
            ["POSTGRES_PORT"] = "5544",
            ["POSTGRES_DB"] = "trackfast_docker",
            ["POSTGRES_USER"] = "docker_user",
            ["POSTGRES_PASSWORD"] = "docker_password",
            ["Postgres:Host"] = "localhost",
            ["Postgres:Database"] = "trackfast_local"
        });

        // Act
        var cadena = PostgresConnectionFactory.Resolve(configuration);
        var constructor = new NpgsqlConnectionStringBuilder(cadena);

        // Assert
        Assert.Equal("postgres-docker", constructor.Host);
        Assert.Equal(5544, constructor.Port);
        Assert.Equal("trackfast_docker", constructor.Database);
        Assert.Equal("docker_user", constructor.Username);
        Assert.Equal("docker_password", constructor.Password);
    }

    [Fact]
    public void ConstruyeLaCadenaDesdeLaSeccionDelPerfil()
    {
        // Arrange
        var configuration = CrearConfiguracion(new Dictionary<string, string?>
        {
            ["Postgres:Host"] = "postgres",
            ["Postgres:Port"] = "5432",
            ["Postgres:Database"] = "trackfast",
            ["Postgres:Username"] = "trackfast",
            ["Postgres:Password"] = "secreto",
            ["Postgres:SslMode"] = "Require"
        });

        // Act
        var cadena = PostgresConnectionFactory.Resolve(configuration);
        var constructor = new NpgsqlConnectionStringBuilder(cadena);

        // Assert
        Assert.Equal("postgres", constructor.Host);
        Assert.Equal("trackfast", constructor.Database);
        Assert.Equal("trackfast", constructor.Username);
        Assert.Equal("secreto", constructor.Password);
        Assert.Equal(SslMode.Require, constructor.SslMode);
    }

    [Fact]
    public void DevuelveNullCuandoNoHayHostConfigurado()
    {
        // Arrange
        var configuration = CrearConfiguracion(new Dictionary<string, string?>
        {
            ["Postgres:Host"] = "",
            ["Postgres:Port"] = "5432"
        });

        // Act
        var resultado = PostgresConnectionFactory.Resolve(configuration);
        // Assert
        Assert.Null(resultado);
    }

    private static IConfiguration CrearConfiguracion(Dictionary<string, string?> valores) =>
        new ConfigurationBuilder().AddInMemoryCollection(valores).Build();
}
