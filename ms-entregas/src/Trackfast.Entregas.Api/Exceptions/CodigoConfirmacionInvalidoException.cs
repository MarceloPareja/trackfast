namespace ec.edu.espe.trackfast.Exceptions;

public sealed class CodigoConfirmacionInvalidoException : TrackfastException
{
    public CodigoConfirmacionInvalidoException()
        : base("El código de confirmación no corresponde a la entrega.",
            StatusCodes.Status400BadRequest,
            "Código de confirmación inválido",
            "entrega.codigo_invalido")
    {
    }
}
