namespace ec.edu.espe.trackfast.Exceptions;

public sealed class ServicioExternoNoDisponibleException : TrackfastException
{
    public ServicioExternoNoDisponibleException(string mensaje)
        : base(mensaje,
            StatusCodes.Status503ServiceUnavailable,
            "Servicio externo no disponible",
            "servicio.info_no_disponible")
    {
    }
}
