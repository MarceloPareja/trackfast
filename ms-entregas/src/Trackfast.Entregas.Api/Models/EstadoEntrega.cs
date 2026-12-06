namespace ec.edu.espe.trackfast.Models;

public sealed class EstadoEntrega
{
    public Guid Id { get; set; }

    public Guid IdEntrega { get; set; }

    public string EstadoAnterior { get; set; } = string.Empty;

    public string EstadoNuevo { get; set; } = string.Empty;

    public DateTime Ocurrido { get; set; } = DateTime.UtcNow;

    public Entrega? Entrega { get; set; }
}
