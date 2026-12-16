namespace ec.edu.espe.trackfast.Exceptions;

public sealed class ReferenciaNoEncontradaException(string nombre) : TrackfastException(
    $"No existe el registro de {nombre}.", 404, "Referencia no encontrada", "referencia.no_encontrada");
