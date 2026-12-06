namespace ec.edu.espe.trackfast.Models;

public sealed class Incidencia
{
    public Guid Id { get; set; }

    public Guid IdEntrega { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public string? Observaciones { get; set; }

    public DateTime Reportada { get; set; } = DateTime.UtcNow;

    public Entrega? Entrega { get; set; }
}
