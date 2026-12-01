namespace ec.edu.espe.trackfast.DTOs.Clientes.Salida;

/// <summary>
/// Respuesta de la creación de un cliente. Incluye el código de identificación
/// generado, que solo se muestra en este momento.
/// </summary>
public sealed class ClienteCreadoDto : ClienteDto
{
    public string CodVerificacion { get; init; } = string.Empty;
}
