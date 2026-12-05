namespace ec.edu.espe.trackfast.Configuration;

public sealed class JwtOptions
{
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "trackfast";

    public string Audience { get; set; } = "trackfast-clients";
}
