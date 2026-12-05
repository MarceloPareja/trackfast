namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

public sealed class RecorridoDto
{
    public Guid Id { get; set; }

    public Guid IdRepartidorRef { get; set; }

    public DateOnly Fecha { get; set; }

    public string? Observaciones { get; set; }

    public int TotalEntregas { get; set; }

    public DateTime Creado { get; set; }
}
