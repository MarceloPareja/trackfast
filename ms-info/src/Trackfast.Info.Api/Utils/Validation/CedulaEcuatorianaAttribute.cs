using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.Utils.Validation;

/// <summary>
/// Valida que una cadena sea una cédula ecuatoriana de persona natural:
/// 10 dígitos, provincia entre 01 y 24, tercer dígito menor a 6 y dígito
/// verificador correcto según el algoritmo módulo 10.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class CedulaEcuatorianaAttribute : ValidationAttribute
{
    private const int LongitudCedula = 10;
    private static readonly int[] Coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };

    public CedulaEcuatorianaAttribute()
        : base("La cédula no es una cédula ecuatoriana válida.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string cedula && EsCedulaValida(cedula);
    }

    public static bool EsCedulaValida(string? cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula))
        {
            return false;
        }

        cedula = cedula.Trim();

        if (cedula.Length != LongitudCedula || !cedula.All(char.IsAsciiDigit))
        {
            return false;
        }

        var provincia = int.Parse(cedula[..2]);
        if (provincia is < 1 or > 24)
        {
            return false;
        }

        // El tercer dígito menor a 6 identifica a las personas naturales.
        if (cedula[2] - '0' >= 6)
        {
            return false;
        }

        var suma = 0;
        for (var i = 0; i < Coeficientes.Length; i++)
        {
            var producto = (cedula[i] - '0') * Coeficientes[i];
            if (producto > 9)
            {
                producto -= 9;
            }

            suma += producto;
        }

        var digitoVerificador = (10 - (suma % 10)) % 10;
        return digitoVerificador == cedula[9] - '0';
    }
}
