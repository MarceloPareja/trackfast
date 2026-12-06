namespace ec.edu.espe.trackfast.Exceptions;

public sealed class ReglaNegocioException : TrackfastException
{
    public ReglaNegocioException(string mensaje, Exception? causa = null)
        : base(mensaje, StatusCodes.Status409Conflict, "Regla de negocio", "regla.negocio", causa)
    {
    }
}
