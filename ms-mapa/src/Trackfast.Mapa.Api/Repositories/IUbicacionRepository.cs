namespace ec.edu.espe.trackfast.Mapa;

public interface IUbicacionRepository
{
    Task GuardarAsync(Ubicacion posicion, CancellationToken ct);
    Task<IReadOnlyList<Ubicacion>> LeerAsync(string entrega, DateTime? desde, int limite, CancellationToken ct);
    Task ComprobarAsync(CancellationToken ct);
}
