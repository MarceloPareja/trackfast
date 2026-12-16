namespace ec.edu.espe.trackfast.DTOs.Integracion.Info;

public sealed class PaqueteResumenDto
{
    public Guid Id { get; set; }
    public Guid IdClienteRef { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public string CodGuia { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;
}
