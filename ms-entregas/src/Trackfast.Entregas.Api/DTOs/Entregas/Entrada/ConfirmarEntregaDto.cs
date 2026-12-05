using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Entrada;

public sealed class ConfirmarEntregaDto
{
    [Required(ErrorMessage = "El código de confirmación es obligatorio.")]
    [StringLength(64, MinimumLength = 4)]
    public string Codigo { get; set; } = string.Empty;
}
