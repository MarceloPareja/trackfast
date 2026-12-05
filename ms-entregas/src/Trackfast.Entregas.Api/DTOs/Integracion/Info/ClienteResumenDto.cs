namespace ec.edu.espe.trackfast.DTOs.Integracion.Info;

public sealed class ClienteResumenDto
{
    public Guid Id { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Cedula { get; set; } = string.Empty;

    public string Celular { get; set; } = string.Empty;
}
