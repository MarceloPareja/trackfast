using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Utils.Validation;

namespace ec.edu.espe.trackfast.Models;

/// <summary>
/// Clase base con los datos comunes de las personas registradas en el
/// microservicio de información (clientes y repartidores).
/// No se mapea como entidad ni genera tabla propia en la base de datos:
/// sus propiedades se heredan y se mapean dentro de cada tabla hija.
/// </summary>
public abstract class Persona
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [CedulaEcuatoriana]
    [StringLength(20, ErrorMessage = "La cédula no puede exceder los 20 caracteres.")]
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

    [Required(ErrorMessage = "El número celular es obligatorio.")]
    [CelularEcuatoriano]
    [StringLength(20, ErrorMessage = "El celular no puede exceder los 20 caracteres.")]
    public string Celular { get; set; } = string.Empty;
}
