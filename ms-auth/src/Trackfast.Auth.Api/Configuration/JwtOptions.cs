namespace ec.edu.espe.trackfast.Configuration;

/// <summary>
/// Configuración del token emitido por este microservicio. La misma clave,
/// emisor y audiencia deben estar configurados en el gateway y en los
/// microservicios que validan el token.
/// </summary>
public sealed class JwtOptions
{
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "trackfast";

    public string Audience { get; set; } = "trackfast-clients";

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;
}
