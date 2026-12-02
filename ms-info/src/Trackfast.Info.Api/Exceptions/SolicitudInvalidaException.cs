namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// Error de entrada que incumple las validaciones del dominio o del formato
/// de la solicitud. Se traduce en una respuesta HTTP 400.
/// </summary>
public sealed class SolicitudInvalidaException(string mensaje, Exception? causa = null)
    : TrackfastException(
        mensaje,
        StatusCodes.Status400BadRequest,
        "Datos inválidos",
        "solicitud.invalida",
        causa);
