using ec.edu.espe.trackfast.DTOs.Clientes.Entrada;
using ec.edu.espe.trackfast.DTOs.Clientes.Salida;
using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Utils.Mapping;

/// <summary>
/// Conversiones entre la entidad <see cref="Cliente"/> y sus DTO.
/// </summary>
public static class ClienteMappingExtensions
{
    /// <summary>
    /// Copia los datos del DTO. El servicio valida la entidad y genera su código.
    /// </summary>
    public static Cliente ToEntity(this CrearClienteDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Cliente
        {
            Cedula = dto.Cedula.Trim(),
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Correo = dto.Correo.Trim(),
            Celular = dto.Celular.Trim(),
            DireccionEntrega = dto.Direccion.Trim(),
            DirLatitud = dto.DirLatitud,
            DirLongitud = dto.DirLongitud
        };
    }

    public static ClienteDto ToDto(this Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        return new ClienteDto
        {
            Id = cliente.Id,
            Cedula = cliente.Cedula,
            Nombres = cliente.Nombres,
            Apellidos = cliente.Apellidos,
            Correo = cliente.Correo,
            Celular = cliente.Celular,
            Direccion = cliente.DireccionEntrega,
            DirLatitud = cliente.DirLatitud,
            DirLongitud = cliente.DirLongitud
        };
    }

    public static ClienteCreadoDto ToCreadoDto(this Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        return new ClienteCreadoDto
        {
            Id = cliente.Id,
            Cedula = cliente.Cedula,
            Nombres = cliente.Nombres,
            Apellidos = cliente.Apellidos,
            Correo = cliente.Correo,
            Celular = cliente.Celular,
            Direccion = cliente.DireccionEntrega,
            DirLatitud = cliente.DirLatitud,
            DirLongitud = cliente.DirLongitud,
            CodVerificacion = cliente.CodIdentificacion
        };
    }

    /// <summary>
    /// Copia únicamente los campos presentes; la validación corresponde al servicio.
    /// </summary>
    public static void AplicarPatch(this Cliente cliente, ActualizarClienteDto dto)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Nombres is not null)
        {
            cliente.Nombres = dto.Nombres.Trim();
        }

        if (dto.Apellidos is not null)
        {
            cliente.Apellidos = dto.Apellidos.Trim();
        }

        if (dto.Correo is not null)
        {
            cliente.Correo = dto.Correo.Trim();
        }

        if (dto.Celular is not null)
        {
            cliente.Celular = dto.Celular.Trim();
        }

        if (dto.Direccion is not null)
        {
            cliente.DireccionEntrega = dto.Direccion.Trim();
        }

        if (dto.DirLatitud.HasValue)
        {
            cliente.DirLatitud = dto.DirLatitud.Value;
        }

        if (dto.DirLongitud.HasValue)
        {
            cliente.DirLongitud = dto.DirLongitud.Value;
        }

    }
}
