namespace ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;

public sealed class TokenDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public int ExpiraEnSegundos { get; set; }
}
