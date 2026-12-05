namespace ec.edu.espe.trackfast.Exceptions;

public sealed class EntregaNoEncontradaException : TrackfastException
{
    public EntregaNoEncontradaException(Guid id)
        : base($"No existe una entrega con id {id}.",
            StatusCodes.Status404NotFound,
            "Entrega no encontrada",
            "entrega.no_encontrada")
    {
    }
}
