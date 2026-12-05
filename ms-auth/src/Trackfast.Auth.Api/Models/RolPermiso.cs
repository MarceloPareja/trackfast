namespace ec.edu.espe.trackfast.Models;

public sealed class RolPermiso
{
    public Guid IdRol { get; set; }

    public Guid IdPermiso { get; set; }

    public Rol? Rol { get; set; }

    public Permiso? Permiso { get; set; }
}
