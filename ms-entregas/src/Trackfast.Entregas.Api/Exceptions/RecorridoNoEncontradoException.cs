namespace ec.edu.espe.trackfast.Exceptions;

public sealed class RecorridoNoEncontradoException : TrackfastException
{
    public RecorridoNoEncontradoException(Guid id)
        : base($"No existe un recorrido con id {id}.",
            StatusCodes.Status404NotFound,
            "Recorrido no encontrado",
            "recorrido.no_encontrado")
    {
    }
}
