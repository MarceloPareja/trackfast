namespace ec.edu.espe.trackfast.Exceptions;

public sealed class EstadoEntregaInvalidoException : TrackfastException
{
    public EstadoEntregaInvalidoException(string mensaje)
        : base(mensaje,
            StatusCodes.Status409Conflict,
            "Estado de entrega inválido",
            "entrega.estado_invalido")
    {
    }
}
