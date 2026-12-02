namespace ec.edu.espe.trackfast.Exceptions;

/// <summary>
/// No fue posible generar un código de identificación único. Regla de negocio
/// de DECISIONES.md: el código debe ser único y aleatorio por seguridad.
/// </summary>
public sealed class CodigoIdentificacionDuplicadoException(Exception? causa = null)
    : ReglaNegocioException(
        "No fue posible generar un código de identificación único. Intente nuevamente.",
        "cliente.codigo_duplicado",
        causa);
