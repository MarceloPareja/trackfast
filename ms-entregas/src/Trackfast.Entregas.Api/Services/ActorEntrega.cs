namespace ec.edu.espe.trackfast.Services;

public interface IActorEntrega
{
    bool EsAdministrador { get; }
    string CodigoEmpleado { get; }
}

public sealed class ActorEntrega(IHttpContextAccessor accessor) : IActorEntrega
{
    public bool EsAdministrador => accessor.HttpContext?.User.IsInRole("Administrador") == true
        || accessor.HttpContext?.User.IsInRole("Supervisor") == true;
    public string CodigoEmpleado => accessor.HttpContext?.User.FindFirst("codigoEmpleado")?.Value ?? string.Empty;
}
