using ec.edu.espe.trackfast.DTOs.Autenticacion.Salida;
using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Utils.Mapping;

public static class CuentaMappingExtensions
{
    public static CuentaDto ToDto(this Cuenta cuenta) => new()
    {
        Id = cuenta.Id,
        Usuario = cuenta.Usuario,
        Correo = cuenta.Correo,
        Rol = cuenta.Rol?.Nombre ?? string.Empty,
        Activa = cuenta.Activa,
        CodigoEmpleadoRef = cuenta.CodigoEmpleadoRef,
        UltimoInicioSesion = cuenta.UltimoInicioSesion
    };
}
