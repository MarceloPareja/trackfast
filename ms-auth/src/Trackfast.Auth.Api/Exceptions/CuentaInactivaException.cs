namespace ec.edu.espe.trackfast.Exceptions;

public sealed class CuentaInactivaException : TrackfastException
{
    public CuentaInactivaException()
        : base("La cuenta está deshabilitada.",
            StatusCodes.Status403Forbidden,
            "Cuenta inactiva",
            "autenticacion.cuenta_inactiva")
    {
    }
}
