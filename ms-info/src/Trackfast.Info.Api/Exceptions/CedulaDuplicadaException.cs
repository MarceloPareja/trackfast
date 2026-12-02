namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// La cédula ya pertenece a otro cliente. Regla de negocio de DECISIONES.md.
/// </summary>
public sealed class CedulaDuplicadaException(Exception? causa = null)
    : ReglaNegocioException(
        "Ya existe un cliente registrado con esa cédula.",
        "cliente.cedula_duplicada",
        causa);
