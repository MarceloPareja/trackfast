using ec.edu.espe.trackfast.Utils.Security;

namespace ec.edu.espe.trackfast.Tests.Autenticacion;

public class RefreshTokenGeneratorTests
{
    private readonly RefreshTokenGenerator _generator = new();

    [Fact]
    public void GeneratedTokensAreUniqueAndVerifiable()
    {
        // Arrange
        var generator = _generator;
        // Act
        var primero = generator.Generar();
        var segundo = _generator.Generar();

        // Assert
        Assert.NotEqual(primero, segundo);
        Assert.Equal(_generator.Hash(primero), _generator.Hash(primero));
        Assert.NotEqual(_generator.Hash(primero), _generator.Hash(segundo));
    }
}
