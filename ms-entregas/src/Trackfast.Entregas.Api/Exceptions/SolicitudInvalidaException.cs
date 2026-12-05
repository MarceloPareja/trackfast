namespace ec.edu.espe.trackfast.Exceptions;

public sealed class SolicitudInvalidaException : TrackfastException
{
    public SolicitudInvalidaException(string mensaje, Exception? causa = null)
        : base(mensaje, StatusCodes.Status400BadRequest, "Solicitud inválida", "solicitud.invalida", causa)
    {
    }
}
