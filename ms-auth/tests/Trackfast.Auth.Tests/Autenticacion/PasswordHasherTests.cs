using ec.edu.espe.trackfast.Utils.Security;

namespace ec.edu.espe.trackfast.Tests.Autenticacion;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void HashAndVerifyRoundTrip()
    {
        var hash = _hasher.Hash("ClaveSegura123!");

        Assert.True(_hasher.Verify(hash, "ClaveSegura123!"));
        Assert.False(_hasher.Verify(hash, "OtraClave123!"));
    }

    [Fact]
    public void SamePasswordProducesDifferentHashes()
    {
        var primero = _hasher.Hash("ClaveSegura123!");
        var segundo = _hasher.Hash("ClaveSegura123!");

        Assert.NotEqual(primero, segundo);
    }

    [Fact]
    public void InvalidHashIsRejected()
    {
        Assert.False(_hasher.Verify("formato-invalido", "ClaveSegura123!"));
    }
}
