namespace ec.edu.espe.trackfast.Models;

public sealed class Rol
{
    public Guid Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public ICollection<Cuenta> Cuentas { get; set; } = [];

    public ICollection<RolPermiso> RolesPermisos { get; set; } = [];
}
