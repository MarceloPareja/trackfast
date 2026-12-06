namespace ec.edu.espe.trackfast.Models;

public sealed class Permiso
{
    public Guid Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public ICollection<RolPermiso> RolesPermisos { get; set; } = [];
}
