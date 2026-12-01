using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Utils.Validation;

namespace ec.edu.espe.trackfast.DTOs.Clientes.Entrada;

/// <summary>
/// Datos modificables de un cliente. La cédula y el código de identificación
/// no se actualizan por esta vía. Todos los campos son opcionales.
/// </summary>
[UbicacionEcuador]
public sealed class ActualizarClienteDto : IValidatableObject
{
    [StringLength(150, ErrorMessage = "Los nombres no pueden exceder los 150 caracteres.")]
    public string? Nombres { get; set; }

    [StringLength(150, ErrorMessage = "Los apellidos no pueden exceder los 150 caracteres.")]
    public string? Apellidos { get; set; }

    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [StringLength(150, ErrorMessage = "El correo no puede exceder los 150 caracteres.")]
    public string? Correo { get; set; }

    [CelularEcuatoriano]
    public string? Celular { get; set; }

    [StringLength(500, ErrorMessage = "La dirección no puede exceder los 500 caracteres.")]
    public string? Direccion { get; set; }

    [Range(-90d, 90d, ErrorMessage = "La latitud debe estar entre -90 y 90 grados.")]
    public decimal? DirLatitud { get; set; }

    [Range(-180d, 180d, ErrorMessage = "La longitud debe estar entre -180 y 180 grados.")]
    public decimal? DirLongitud { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var campos = new (string Nombre, object? Valor)[]
        {
            (nameof(Nombres), Nombres),
            (nameof(Apellidos), Apellidos),
            (nameof(Correo), Correo),
            (nameof(Celular), Celular),
            (nameof(Direccion), Direccion),
            (nameof(DirLatitud), DirLatitud),
            (nameof(DirLongitud), DirLongitud)
        };

        if (campos.All(c => c.Valor is null))
        {
            yield return new ValidationResult(
                "Debe enviar al menos un campo para actualizar el cliente.",
                new[] { nameof(Nombres) });
        }

        foreach (var (nombre, valor) in campos)
        {
            if (valor is string texto && string.IsNullOrWhiteSpace(texto))
            {
                yield return new ValidationResult(
                    $"El campo {nombre} no puede estar vacío.",
                    new[] { nombre });
            }
        }

        if (DirLatitud.HasValue != DirLongitud.HasValue)
        {
            yield return new ValidationResult(
                "La latitud y la longitud deben actualizarse juntas.",
                new[] { nameof(DirLatitud), nameof(DirLongitud) });
        }
    }
}
