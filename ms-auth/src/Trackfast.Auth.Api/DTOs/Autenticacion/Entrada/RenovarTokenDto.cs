using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Autenticacion.Entrada;

public sealed class RenovarTokenDto
{
    [Required(ErrorMessage = "El token de renovación es obligatorio.")]
    public string RefreshToken { get; set; } = string.Empty;
}
