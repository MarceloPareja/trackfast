namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// Base de las excepciones controladas del microservicio. Cada excepción
/// conoce el estado HTTP, el título y el código que se expone en la API.
/// </summary>
public abstract class TrackfastException : Exception
{
    protected TrackfastException(
        string mensaje,
        int statusCode,
        string titulo,
        string codigo,
        Exception? causa = null)
        : base(mensaje, causa)
    {
        StatusCode = statusCode;
        Titulo = titulo;
        Codigo = codigo;
    }

    public int StatusCode { get; }

    public string Titulo { get; }

    public string Codigo { get; }
}
