namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// Conflicto con una regla de negocio que no permite completar la operación.
/// Se traduce en una respuesta HTTP 409 y sirve como base para los conflictos
/// específicos de cédula, celular y código de identificación.
/// </summary>
public class ReglaNegocioException : TrackfastException
{
    public ReglaNegocioException(string mensaje, Exception? causa = null)
        : base(
            mensaje,
            StatusCodes.Status409Conflict,
            "Conflicto de negocio",
            "negocio.conflicto",
            causa)
    {
    }

    protected ReglaNegocioException(string mensaje, string codigo, Exception? causa = null)
        : base(
            mensaje,
            StatusCodes.Status409Conflict,
            "Conflicto de negocio",
            codigo,
            causa)
    {
    }
}
