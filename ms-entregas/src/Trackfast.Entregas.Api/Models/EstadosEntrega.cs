namespace ec.edu.espe.trackfast.Models;

public static class EstadosEntrega
{
    public const string Asignada = "Asignada";
    public const string EnProgreso = "En progreso";
    public const string Retrasada = "Retrasada";
    public const string Cancelada = "Cancelada";
    public const string Completada = "Completada";

    public static readonly string[] Todos =
    [
        Asignada, EnProgreso, Retrasada, Cancelada, Completada
    ];
}
