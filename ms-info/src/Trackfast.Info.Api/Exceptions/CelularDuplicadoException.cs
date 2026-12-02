namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// El celular ya pertenece a otro cliente. Regla de negocio de DECISIONES.md.
/// </summary>
public sealed class CelularDuplicadoException(Exception? causa = null)
    : ReglaNegocioException(
        "Ya existe un cliente registrado con ese celular.",
        "cliente.celular_duplicado",
        causa);
