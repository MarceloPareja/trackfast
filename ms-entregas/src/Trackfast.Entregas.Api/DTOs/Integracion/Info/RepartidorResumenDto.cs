namespace ec.edu.espe.trackfast.DTOs.Integracion.Info;

public sealed class RepartidorResumenDto
{
    public Guid Id { get; set; }

    public string CodigoEmpleado { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public bool Disponible { get; set; }
    public int CapacidadMaxima { get; set; }
}
