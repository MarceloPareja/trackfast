namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Recorrido diario de un repartidor. El repartidor es una referencia lógica
/// al perfil de ms-info; no existe clave foránea entre bases.
/// </summary>
public sealed class Recorrido
{
    public Guid Id { get; set; }

    public Guid IdRepartidorRef { get; set; }

    public DateOnly Fecha { get; set; }

    public string? Observaciones { get; set; }

    public DateTime Creado { get; set; } = DateTime.UtcNow;

    public ICollection<Entrega> Entregas { get; set; } = [];
}
