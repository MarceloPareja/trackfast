using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Entrada;

public sealed class CrearIncidenciaDto
{
    [Required(ErrorMessage = "El tipo de incidencia es obligatorio.")]
    [StringLength(64)]
    public string Tipo { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Observaciones { get; set; }
}
