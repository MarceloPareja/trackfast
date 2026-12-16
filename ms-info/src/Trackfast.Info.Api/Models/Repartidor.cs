namespace ec.edu.espe.trackfast.Models;

public sealed class Repartidor : Persona
{
    public string CodigoEmpleado { get; set; } = string.Empty;
    public int CapacidadMaxima { get; set; }
    public bool Disponible { get; set; }
}
