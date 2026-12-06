namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Transición del estado operativo de un paquete. El estado es propiedad de
/// este microservicio; los datos maestros del paquete permanecen en ms-info.
/// </summary>
public sealed class EstadoPaquete
{
    public Guid Id { get; set; }

    public Guid IdPaqueteRef { get; set; }

    public Guid? IdEntregaRef { get; set; }

    public string EstadoAnterior { get; set; } = string.Empty;

    public string EstadoNuevo { get; set; } = string.Empty;

    public DateTime Ocurrido { get; set; } = DateTime.UtcNow;
}
