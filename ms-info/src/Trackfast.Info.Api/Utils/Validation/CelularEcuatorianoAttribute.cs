using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ec.edu.espe.trackfast.Utils.Validation;

/// <summary>
/// Valida números celulares ecuatorianos en formato local (09XXXXXXXX) o
/// internacional (+5939XXXXXXXX).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed partial class CelularEcuatorianoAttribute : ValidationAttribute
{
    private static readonly Regex Patron = PatronCelular();

    public CelularEcuatorianoAttribute()
        : base("El celular no tiene un formato ecuatoriano válido (09XXXXXXXX o +5939XXXXXXXX).")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string celular && Patron.IsMatch(celular.Trim());
    }

    [GeneratedRegex(@"^(?:09|\+5939)\d{8}$")]
    private static partial Regex PatronCelular();
}
