namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

public sealed class IncidenciaDto
{
    public Guid Id { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public string? Observaciones { get; set; }

    public DateTime Reportada { get; set; }
}
