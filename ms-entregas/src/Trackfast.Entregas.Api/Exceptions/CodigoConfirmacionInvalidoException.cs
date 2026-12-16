namespace ec.edu.espe.trackfast.Exceptions;

public sealed class CodigoConfirmacionInvalidoException : TrackfastException
{
    public CodigoConfirmacionInvalidoException()
        : base("El código no verifica la identidad del cliente asignado.",
            StatusCodes.Status400BadRequest,
            "Código de confirmación inválido",
            "entrega.codigo_invalido")
    {
    }
}
