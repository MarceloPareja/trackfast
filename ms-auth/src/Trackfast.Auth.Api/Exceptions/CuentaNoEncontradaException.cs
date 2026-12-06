namespace ec.edu.espe.trackfast.Exceptions;

public sealed class CuentaNoEncontradaException : TrackfastException
{
    public CuentaNoEncontradaException(Guid id)
        : base($"No existe una cuenta con id {id}.",
            StatusCodes.Status404NotFound,
            "Cuenta no encontrada",
            "cuenta.no_encontrada")
    {
    }
}
