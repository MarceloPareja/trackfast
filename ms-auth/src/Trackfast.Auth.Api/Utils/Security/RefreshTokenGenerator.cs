using System.Security.Cryptography;
using System.Text;

namespace ec.edu.espe.trackfast.Utils.Security;

public interface IRefreshTokenGenerator
{
    string Generar();

    string Hash(string token);
}

public sealed class RefreshTokenGenerator : IRefreshTokenGenerator
{
    public string Generar() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
