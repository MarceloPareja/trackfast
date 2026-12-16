namespace ec.edu.espe.trackfast.Exceptions;

public sealed class PermisoDenegadoException() : TrackfastException(
    "La operación no está permitida para este usuario o recorrido.", 403, "Acceso denegado", "autenticacion.permiso_denegado");
