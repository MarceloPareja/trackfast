namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

public sealed class EstadoEntregaDto
{
    public string EstadoAnterior { get; set; } = string.Empty;

    public string EstadoNuevo { get; set; } = string.Empty;

    public DateTime Ocurrido { get; set; }
}
