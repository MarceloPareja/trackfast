using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Utils.Validation;

namespace ec.edu.espe.trackfast.DTOs.Clientes.Entrada;

/// <summary>
/// Datos requeridos para crear un cliente. El código de identificación no se
/// recibe: se genera de forma aleatoria y única en el servidor.
/// </summary>
[UbicacionEcuador]
public sealed class CrearClienteDto
{
    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [CedulaEcuatoriana]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(150, ErrorMessage = "Los nombres no pueden exceder los 150 caracteres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(150, ErrorMessage = "Los apellidos no pueden exceder los 150 caracteres.")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [StringLength(150, ErrorMessage = "El correo no puede exceder los 150 caracteres.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El celular es obligatorio.")]
    [CelularEcuatoriano]
    public string Celular { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección de entrega es obligatoria.")]
    [StringLength(500, ErrorMessage = "La dirección no puede exceder los 500 caracteres.")]
    public string Direccion { get; set; } = string.Empty;

    [Range(-90d, 90d, ErrorMessage = "La latitud debe estar entre -90 y 90 grados.")]
    public decimal DirLatitud { get; set; }

    [Range(-180d, 180d, ErrorMessage = "La longitud debe estar entre -180 y 180 grados.")]
    public decimal DirLongitud { get; set; }
}
