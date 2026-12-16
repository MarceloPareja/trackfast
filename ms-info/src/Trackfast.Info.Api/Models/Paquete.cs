namespace ec.edu.espe.trackfast.Models;

public sealed class Paquete
{
    public Guid Id { get; set; }
    public Guid IdClienteRef { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public string? InstruccionesManejo { get; set; }
    public string CodGuia { get; set; } = string.Empty;
}
