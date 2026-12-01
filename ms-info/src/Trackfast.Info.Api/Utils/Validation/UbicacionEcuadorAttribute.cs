using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Utils.Validation;

/// <summary>
/// Valida que una ubicación se encuentre dentro del territorio del Ecuador.
/// El rango cubre el territorio continental y las Islas Galápagos.
/// Se aplica a nivel de clase sobre los DTO que exponen latitud y longitud.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class UbicacionEcuadorAttribute : ValidationAttribute
{
    public const decimal LatitudMinima = -5.1m;
    public const decimal LatitudMaxima = 1.7m;
    public const decimal LongitudMinima = -92.5m;
    public const decimal LongitudMaxima = -75.0m;

    public UbicacionEcuadorAttribute()
        : base("La ubicación debe estar dentro del territorio del Ecuador.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var ubicacion = value as object ?? validationContext.ObjectInstance;

        switch (ubicacion)
        {
            case CrearClienteDto crear:
                return Validar(crear.DirLatitud, crear.DirLongitud);

            case ActualizarClienteDto actualizar
                when actualizar.DirLatitud.HasValue && actualizar.DirLongitud.HasValue:
                return Validar(actualizar.DirLatitud.Value, actualizar.DirLongitud.Value);

            case Cliente cliente:
                return Validar(cliente.DirLatitud, cliente.DirLongitud);

            default:
                return ValidationResult.Success;
        }
    }

    private ValidationResult? Validar(decimal latitud, decimal longitud)
    {
        var dentroDelRango =
            latitud is >= LatitudMinima and <= LatitudMaxima &&
            longitud is >= LongitudMinima and <= LongitudMaxima;

        return dentroDelRango ? ValidationResult.Success : new ValidationResult(ErrorMessage);
    }
}
