using ec.edu.espe.trackfast.Utils.Security;

namespace ec.edu.espe.trackfast.Tests.Autenticacion;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void HashAndVerifyRoundTrip()
    {
        // Arrange
        const string clave = "ClaveSegura123!";
        var hash = _hasher.Hash(clave);
        // Act
        var correcta = _hasher.Verify(hash, clave);
        var incorrecta = _hasher.Verify(hash, "OtraClave123!");
        // Assert
        Assert.True(correcta);
        Assert.False(incorrecta);
    }

    [Fact]
    public void SamePasswordProducesDifferentHashes()
    {
        // Arrange
        const string clave = "ClaveSegura123!";
        // Act
        var primero = _hasher.Hash(clave);
        var segundo = _hasher.Hash("ClaveSegura123!");

        // Assert
        Assert.NotEqual(primero, segundo);
    }

    [Fact]
    public void InvalidHashIsRejected()
    {
        // Arrange
        const string hash = "formato-invalido";
        // Act
        var resultado = _hasher.Verify(hash, "ClaveSegura123!");
        // Assert
        Assert.False(resultado);
    }

    [Theory]
    [InlineData("0.YQ==.Yg==")]
    [InlineData("-1.YQ==.Yg==")]
    [InlineData("120000.no-base64.no-base64")]
    [InlineData("120000..")]
    public void HashCorruptoNoProduceExcepcion(string hash)
    {
        // Arrange
        var hasher = _hasher;
        // Act
        var resultado = hasher.Verify(hash, "ClaveSegura123!");
        // Assert
        Assert.False(resultado);
    }
}
