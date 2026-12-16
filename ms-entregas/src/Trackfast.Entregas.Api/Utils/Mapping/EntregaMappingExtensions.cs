using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Utils.Mapping;

public static class EntregaMappingExtensions
{
    public static EntregaDto ToDto(this Entrega entrega) => new()
    {
        Id = entrega.Id,
        IdRecorrido = entrega.IdRecorrido,
        IdPaqueteRef = entrega.IdPaqueteRef,
        IdClienteRef = entrega.IdClienteRef,
        Estado = entrega.Estado,
        Asignada = entrega.Asignada,
        Inicio = entrega.Inicio,
        Fin = entrega.Fin,
        CodigoConfirmacion = entrega.CodigoConfirmacion,
        CodigoRastreo = entrega.CodigoRastreo
    };

    public static IncidenciaDto ToDto(this Incidencia incidencia) => new()
    {
        Id = incidencia.Id,
        Tipo = incidencia.Tipo,
        Observaciones = incidencia.Observaciones,
        Reportada = incidencia.Reportada
    };
}
