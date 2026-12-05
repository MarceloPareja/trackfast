using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Entrada;

public sealed class CambiarEstadoEntregaDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(32)]
    public string Estado { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Observaciones { get; set; }
}
