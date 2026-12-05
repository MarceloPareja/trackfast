namespace ec.edu.espe.trackfast.Exceptions;

public sealed class CredencialesInvalidasException : TrackfastException
{
    public CredencialesInvalidasException()
        : base("El usuario o la clave no son correctos.",
            StatusCodes.Status401Unauthorized,
            "Credenciales inválidas",
            "autenticacion.credenciales_invalidas")
    {
    }
}
