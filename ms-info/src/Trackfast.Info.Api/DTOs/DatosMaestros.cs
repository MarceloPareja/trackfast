using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Utils.Validation;

namespace ec.edu.espe.trackfast.DTOs;

public sealed class RepartidorEntrada
{
    [Required, CedulaEcuatoriana] public string Cedula { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Nombres { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Apellidos { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Correo { get; set; } = string.Empty;
    [Required, CelularEcuatoriano] public string Celular { get; set; } = string.Empty;
    [Required, StringLength(64)] public string CodigoEmpleado { get; set; } = string.Empty;
    [Range(1, 1000)] public int CapacidadMaxima { get; set; }
    public bool Disponible { get; set; }
}

public sealed class RepartidorSalida
{
    public Guid Id { get; set; }
    public string Cedula { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
    public string CodigoEmpleado { get; set; } = string.Empty;
    public int CapacidadMaxima { get; set; }
    public bool Disponible { get; set; }
}

public sealed class PaqueteEntrada
{
    public Guid IdClienteRef { get; set; }
    [Required, StringLength(128)] public string Descripcion { get; set; } = string.Empty;
    [Required, StringLength(2000)] public string Detalle { get; set; } = string.Empty;
    [StringLength(2000)] public string? InstruccionesManejo { get; set; }
}

public sealed class PaqueteSalida
{
    public Guid Id { get; set; }
    public Guid IdClienteRef { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public string? InstruccionesManejo { get; set; }
    public string CodGuia { get; set; } = string.Empty;
}
