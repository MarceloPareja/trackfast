namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Token opaco de renovación. Solo se persiste su hash, nunca el valor que
/// recibe el cliente.
/// </summary>
public sealed class RefreshToken
{
    public Guid Id { get; set; }
    public uint Version { get; set; }

    public Guid IdCuenta { get; set; }

    public string HashToken { get; set; } = string.Empty;

    public DateTime Creado { get; set; } = DateTime.UtcNow;

    public DateTime Expira { get; set; }

    public DateTime? Revocado { get; set; }

    public Cuenta? Cuenta { get; set; }
}
