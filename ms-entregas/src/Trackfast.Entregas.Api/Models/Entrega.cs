namespace ec.edu.espe.trackfast.Models;

public sealed class Entrega
{
    public Guid Id { get; set; }
    public uint Version { get; set; }

    public Guid IdRecorrido { get; set; }

    public Guid IdPaqueteRef { get; set; }

    public Guid? IdClienteRef { get; set; }

    public string Estado { get; set; } = EstadosEntrega.Asignada;

    public DateTime Asignada { get; set; } = DateTime.UtcNow;

    public DateTime? Inicio { get; set; }

    public DateTime? Fin { get; set; }

    public string CodigoConfirmacion { get; set; } = string.Empty;
    public string CodigoRastreo { get; set; } = string.Empty;

    public Recorrido? Recorrido { get; set; }

    public ICollection<EstadoEntrega> Estados { get; set; } = [];

    public ICollection<Incidencia> Incidencias { get; set; } = [];
}
