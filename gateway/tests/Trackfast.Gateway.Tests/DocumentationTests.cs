namespace ec.edu.espe.trackfast.Tests;

public class DocumentationTests
{
    [Fact]
    public void ReadmeDescribesTheGatewayRoutes()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        var readme = File.ReadAllText(FindRepositoryFile("gateway", "README.md"));

        // Assert
        Assert.Contains("YARP", readme);
        Assert.Contains("/api/autenticacion", readme);
        Assert.Contains("/api/informacion", readme);
        Assert.Contains("/api/entregas", readme);
    }

    [Fact]
    public void ApiDocumentationExists()
    {
        // Arrange: datos y dependencias del fixture de esta prueba.
        // Act
        var document = File.ReadAllText(FindRepositoryFile("gateway", "docs", "api", "GATEWAY.md"));

        // Assert
        Assert.Contains("10069", document);
        Assert.Contains("JWT", document);
    }

    private static string FindRepositoryFile(params string[] parts)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "docs", "05-datos")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return Path.Combine([directory!.FullName, .. parts]);
    }
}
