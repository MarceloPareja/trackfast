namespace ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;

public sealed class ValidarRespuestaDto
{
    public bool Valido { get; set; }

    public Guid? IdCuenta { get; set; }

    public string? Usuario { get; set; }

    public string? Rol { get; set; }

    public string[] Permisos { get; set; } = [];
}
