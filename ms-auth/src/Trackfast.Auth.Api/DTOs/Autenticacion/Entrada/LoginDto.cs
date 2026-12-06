using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Autenticacion.Entrada;

public sealed class LoginDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(64, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 64 caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "La clave debe tener entre 8 y 128 caracteres.")]
    public string Clave { get; set; } = string.Empty;
}
