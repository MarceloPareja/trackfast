using ec.edu.espe.trackfast.DTOs.Entregas.Salida;
using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Utils.Mapping;

public static class RecorridoMappingExtensions
{
    public static RecorridoDto ToDto(this Recorrido recorrido) => new()
    {
        Id = recorrido.Id,
        IdRepartidorRef = recorrido.IdRepartidorRef,
        Fecha = recorrido.Fecha,
        Observaciones = recorrido.Observaciones,
        TotalEntregas = recorrido.Entregas.Count,
        Creado = recorrido.Creado
    };
}
