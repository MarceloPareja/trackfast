using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Clientes.Entrada;

/// <summary>
/// Código de identidad enviado para verificar al cliente (CU15).
/// </summary>
public sealed class VerificarCodigoDto
{
    [Required(ErrorMessage = "El código de verificación es obligatorio.")]
    [StringLength(12, MinimumLength = 12, ErrorMessage = "El código de verificación debe tener 12 caracteres.")]
    public string Codigo { get; set; } = string.Empty;
}
