namespace ec.edu.espe.trackfast.DTOs.Clientes.Salida;

/// <summary>
/// Resultado de la verificación del código de identidad de un cliente.
/// </summary>
public sealed class ResultadoVerificacionDto
{
    public Guid Id { get; init; }

    public bool Valido { get; init; }
}
