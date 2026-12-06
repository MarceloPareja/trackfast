namespace ec.edu.espe.trackfast.Configuration;

/// <summary>
/// Parámetros de validación del token emitido por ms-auth.
/// En desarrollo se usa una clave simétrica compartida; en preproducción y
/// producción la clave se inyecta con la variable Jwt__Key o un secreto.
/// </summary>
public sealed class JwtOptions
{
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "trackfast";

    public string Audience { get; set; } = "trackfast-clients";
}
