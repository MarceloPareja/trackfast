using System.Reflection;

namespace ec.edu.espe.trackfast.Tests.Seed;

public sealed class TestingSeedResourceTests
{
    [Fact]
    public void ElScriptDeTestingEstaIncrustadoEnLaApi()
    {
        var assembly = typeof(Program).Assembly;
        var recurso = assembly.GetManifestResourceStream(
            "Trackfast.Info.Api.Data.Seed.seed_postgres.sql");

        Assert.NotNull(recurso);
        using var reader = new StreamReader(recurso!);
        var contenido = reader.ReadToEnd();

        Assert.Contains("INSERT INTO clientes", contenido);
        Assert.Contains("0923456784", contenido);
        Assert.Contains("K7Q2M9X4T1B8", contenido);
        Assert.Contains("1756789044", contenido);
    }
}
