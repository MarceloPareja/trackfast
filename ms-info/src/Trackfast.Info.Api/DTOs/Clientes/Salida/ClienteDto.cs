namespace ec.edu.espe.trackfast.DTOs.Clientes.Salida;

/// <summary>
/// Representación de un cliente para las consultas. No incluye el código de
/// identificación: solo se entrega al momento de la creación.
/// </summary>
public class ClienteDto
{
    public Guid Id { get; init; }

    public string Cedula { get; init; } = string.Empty;

    public string Nombres { get; init; } = string.Empty;

    public string Apellidos { get; init; } = string.Empty;

    public string Correo { get; init; } = string.Empty;

    public string Celular { get; init; } = string.Empty;

    public string Direccion { get; init; } = string.Empty;

    public decimal DirLatitud { get; init; }

    public decimal DirLongitud { get; init; }
}
