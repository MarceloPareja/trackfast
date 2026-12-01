namespace ec.edu.espe.trackfast.Exceptions;

public sealed class ReglaNegocioException(string mensaje, Exception? causa = null)
    : Exception(mensaje, causa);
