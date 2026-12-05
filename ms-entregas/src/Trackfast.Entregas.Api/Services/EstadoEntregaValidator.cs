using ec.edu.espe.trackfast.Models;

namespace ec.edu.espe.trackfast.Services;

/// <summary>
/// Reglas de transición del estado de una entrega. La entrega nace asignada,
/// avanza a en progreso y termina completada o cancelada. Retrasada es un
/// estado intermedio que puede volver a en progreso.
/// </summary>
public static class EstadoEntregaValidator
{
    private static readonly Dictionary<string, string[]> Transiciones = new(StringComparer.OrdinalIgnoreCase)
    {
        [EstadosEntrega.Asignada] = [EstadosEntrega.EnProgreso, EstadosEntrega.Cancelada],
        [EstadosEntrega.EnProgreso] = [EstadosEntrega.Retrasada, EstadosEntrega.Cancelada, EstadosEntrega.Completada],
        [EstadosEntrega.Retrasada] = [EstadosEntrega.EnProgreso, EstadosEntrega.Cancelada, EstadosEntrega.Completada],
        [EstadosEntrega.Completada] = [],
        [EstadosEntrega.Cancelada] = []
    };

    public static string? Normalizar(string estado) =>
        EstadosEntrega.Todos.FirstOrDefault(conocido =>
            string.Equals(conocido, estado.Trim(), StringComparison.OrdinalIgnoreCase));

    public static bool EsTransicionValida(string estadoActual, string estadoNuevo) =>
        Transiciones.TryGetValue(estadoActual, out var permitidos)
        && permitidos.Contains(estadoNuevo, StringComparer.OrdinalIgnoreCase);

    public static string MapearEstadoPaquete(string estadoEntrega) => estadoEntrega switch
    {
        EstadosEntrega.Asignada => "Pendiente",
        EstadosEntrega.EnProgreso => "En distribución",
        EstadosEntrega.Retrasada => "En distribución",
        EstadosEntrega.Completada => "Entregado",
        EstadosEntrega.Cancelada => "Almacenado",
        _ => "Almacenado"
    };
}
