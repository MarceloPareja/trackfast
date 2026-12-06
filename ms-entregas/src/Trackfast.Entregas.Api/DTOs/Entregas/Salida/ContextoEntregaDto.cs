using ec.edu.espe.trackfast.DTOs.Integracion.Info;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Salida;

/// <summary>
/// Vista combinada de la entrega con los datos maestros que pertenecen a
/// ms-info. Demuestra la comunicación HTTP entre microservicios.
/// </summary>
public sealed class ContextoEntregaDto
{
    public EntregaDto Entrega { get; set; } = new();

    public ClienteResumenDto? Cliente { get; set; }

    public PaqueteResumenDto? Paquete { get; set; }

    public RepartidorResumenDto? Repartidor { get; set; }
}
