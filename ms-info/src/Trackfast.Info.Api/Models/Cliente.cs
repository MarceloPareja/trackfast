using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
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
    private const string AlfabetoCodigo = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int LongitudCodigoPorDefecto = 12;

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

    /// <summary>
    /// Crea un cliente validando sus datos. Si no se recibe un código de
    /// identificación, se genera uno aleatorio y único.
    /// </summary>
    /// <exception cref="ValidationException">
    /// Se lanza cuando alguno de los datos no cumple las reglas de validación.
    /// </exception>
    public static Cliente Crear(
        string cedula,
        string nombres,
        string apellidos,
        string correo,
        string celular,
        string direccionEntrega,
        decimal dirLatitud,
        decimal dirLongitud,
        string? codIdentificacion = null)
    {
        var cliente = new Cliente
        {
            Cedula = cedula?.Trim() ?? string.Empty,
            Nombres = nombres?.Trim() ?? string.Empty,
            Apellidos = apellidos?.Trim() ?? string.Empty,
            Correo = correo?.Trim() ?? string.Empty,
            Celular = celular?.Trim() ?? string.Empty,
            DireccionEntrega = direccionEntrega?.Trim() ?? string.Empty,
            DirLatitud = dirLatitud,
            DirLongitud = dirLongitud,
            CodIdentificacion = string.IsNullOrWhiteSpace(codIdentificacion)
                ? GenerarCodigoIdentificacion()
                : codIdentificacion.Trim()
        };

        cliente.Validar();
        return cliente;
    }

    /// <summary>
    /// Ejecuta las reglas de validación declaradas en la entidad y en su
    /// clase base. Se usa al momento de crear o modificar un cliente.
    /// </summary>
    /// <exception cref="ValidationException">
    /// Se lanza con el detalle de todos los errores encontrados.
    /// </exception>
    public void Validar()
    {
        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(this);

        if (!Validator.TryValidateObject(this, contexto, resultados, validateAllProperties: true))
        {
            var mensajes = resultados
                .Select(r => r.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m));

            throw new ValidationException(string.Join(" ", mensajes));
        }
    }

    /// <summary>
    /// Genera un código aleatorio alfanumérico para verificar la identidad
    /// del cliente. La unicidad se garantiza con el índice único de la BD.
    /// </summary>
    public static string GenerarCodigoIdentificacion(int longitud = LongitudCodigoPorDefecto)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(longitud, 1);

        return string.Create(longitud, AlfabetoCodigo, (destino, alfabeto) =>
        {
            for (var i = 0; i < destino.Length; i++)
            {
                destino[i] = alfabeto[RandomNumberGenerator.GetInt32(alfabeto.Length)];
            }
        });
    }
}
