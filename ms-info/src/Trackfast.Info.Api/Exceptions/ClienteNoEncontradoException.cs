namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// El cliente solicitado no existe. Se traduce en una respuesta HTTP 404.
/// </summary>
public sealed class ClienteNoEncontradoException(string mensaje)
    : TrackfastException(
        mensaje,
        StatusCodes.Status404NotFound,
        "Cliente no encontrado",
        "cliente.no_encontrado");
