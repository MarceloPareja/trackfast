using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Utils.Validation;

namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Cliente que recibe los paquetes entregados por la empresa.
/// Hereda los datos personales de <see cref="Persona"/> y agrega la
/// ubicación de entrega y el código de verificación de identidad.
/// </summary>
[UbicacionEcuador]
public class Cliente : Persona
{
    [Required(ErrorMessage = "La dirección de entrega es obligatoria.")]
    [StringLength(500, ErrorMessage = "La dirección no puede exceder los 500 caracteres.")]
    public string DireccionEntrega { get; set; } = string.Empty;

    [Range(-90d, 90d, ErrorMessage = "La latitud debe estar entre -90 y 90 grados.")]
    public decimal DirLatitud { get; set; }

    [Range(-180d, 180d, ErrorMessage = "La longitud debe estar entre -180 y 180 grados.")]
    public decimal DirLongitud { get; set; }

    [Required(ErrorMessage = "El código de identificación es obligatorio.")]
    [StringLength(100, ErrorMessage = "El código de identificación no puede exceder los 100 caracteres.")]
    public string CodIdentificacion { get; set; } = string.Empty;
}
