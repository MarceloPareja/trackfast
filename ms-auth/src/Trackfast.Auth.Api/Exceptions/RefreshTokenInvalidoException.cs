namespace ec.edu.espe.trackfast.Exceptions;

public sealed class RefreshTokenInvalidoException : TrackfastException
{
    public RefreshTokenInvalidoException()
        : base("El token de renovación no es válido o ha expirado.",
            StatusCodes.Status401Unauthorized,
            "Token de renovación inválido",
            "autenticacion.refresh_invalido")
    {
    }
}
