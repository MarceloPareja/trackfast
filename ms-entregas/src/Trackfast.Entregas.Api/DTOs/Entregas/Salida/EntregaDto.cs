namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

public sealed class EntregaDto
{
    public Guid Id { get; set; }

    public Guid IdRecorrido { get; set; }

    public Guid IdPaqueteRef { get; set; }

    public Guid? IdClienteRef { get; set; }

    public string Estado { get; set; } = string.Empty;

    public DateTime Asignada { get; set; }

    public DateTime? Inicio { get; set; }

    public DateTime? Fin { get; set; }

    public string CodigoConfirmacion { get; set; } = string.Empty;
    public string CodigoRastreo { get; set; } = string.Empty;
}
