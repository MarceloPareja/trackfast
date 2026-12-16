namespace ec.edu.espe.trackfast.Mapa;

public interface IContextoEntregaClient
{
    Task<ContextoUbicacion> ConsultarAsync(Guid entrega, CancellationToken ct);
    Task<ContextoUbicacion> RastrearAsync(string codigo, CancellationToken ct);
}
