namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Credenciales y estado de acceso de un usuario del sistema. Los datos
/// personales del repartidor permanecen en ms-info; aquí solo se guarda una
/// referencia lógica por código de empleado.
/// </summary>
public sealed class Cuenta
{
    public Guid Id { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public string HashClave { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public Guid IdRol { get; set; }

    public bool Activa { get; set; } = true;

    public string? CodigoEmpleadoRef { get; set; }

    public DateTime? UltimoInicioSesion { get; set; }

    public DateTime Creada { get; set; } = DateTime.UtcNow;

    public Rol? Rol { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
