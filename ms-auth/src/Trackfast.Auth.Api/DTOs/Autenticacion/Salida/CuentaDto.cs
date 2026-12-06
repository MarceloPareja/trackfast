namespace ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;

public sealed class CuentaDto
{
    public Guid Id { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Activa { get; set; }

    public string? CodigoEmpleadoRef { get; set; }

    public DateTime? UltimoInicioSesion { get; set; }
}
