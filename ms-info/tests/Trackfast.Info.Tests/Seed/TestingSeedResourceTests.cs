using System.Reflection;

namespace ec.edu.espe.trackfast.Tests.Seed;

public sealed class TestingSeedResourceTests
{
    [Fact]
    public void ElScriptDeTestingEstaIncrustadoEnLaApi()
    {
        // Arrange
        var assembly = typeof(Program).Assembly;
        // Act
        var recurso = assembly.GetManifestResourceStream(
            "Trackfast.Info.Api.Data.Seed.seed_postgres.sql");

        using var reader = new StreamReader(recurso!);
        var contenido = reader.ReadToEnd();
        // Assert
        Assert.NotNull(recurso);
        Assert.Contains("INSERT INTO clientes", contenido);
        Assert.Contains("0923456784", contenido);
        Assert.Contains("K7Q2M9X4T1B8", contenido);
        Assert.Contains("1756789044", contenido);
    }
}
