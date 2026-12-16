namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

public sealed class SeguimientoEntregaDto
{
    public Guid IdEntrega { get; set; }
    public Guid IdRecorrido { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime? Inicio { get; set; }
    public int? PendientesDelante { get; set; }
    public bool EsSuTurno { get; set; }
    public IReadOnlyList<IncidenciaPublicaDto> Incidencias { get; set; } = [];
}

public sealed class IncidenciaPublicaDto
{
    public string Tipo { get; set; } = string.Empty;
    public DateTime Reportada { get; set; }
}

public sealed class ResumenEntregasDto
{
    public int Total { get; set; }
    public int Entregadas { get; set; }
    public int Pendientes { get; set; }
    public int Retrasadas { get; set; }
    public int ConIncidencias { get; set; }
}
