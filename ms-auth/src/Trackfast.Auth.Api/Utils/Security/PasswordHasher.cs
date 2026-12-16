using System.Security.Cryptography;

namespace ec.edu.espe.trackfast.Utils.Security;

public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string hash, string password);
}

/// <summary>
/// Hash de contraseñas con PBKDF2-SHA256 y sal aleatoria. El formato persistido
/// es iteraciones.sal.clave en Base64.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 120_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public bool Verify(string hash, string password)
    {
        if (string.IsNullOrEmpty(hash)) return false;
        var partes = hash.Split('.', 3);
        if (partes.Length != 3 || !int.TryParse(partes[0], out var iteraciones) || iteraciones is < 1 or > 1_000_000)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(partes[1]);
            var esperado = Convert.FromBase64String(partes[2]);
            if (salt.Length != SaltSize || esperado.Length != KeySize) return false;
            var calculado = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteraciones, Algorithm, esperado.Length);
            return CryptographicOperations.FixedTimeEquals(esperado, calculado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
