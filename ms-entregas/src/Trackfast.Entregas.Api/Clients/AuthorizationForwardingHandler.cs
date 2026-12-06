namespace ec.edu.espe.trackfast.Clients;

/// <summary>
/// Reenvía el token del usuario que llegó al gateway para que ms-info pueda
/// autorizar la consulta con la misma identidad. Las llamadas internas no
/// pasan por el gateway.
/// </summary>
public sealed class AuthorizationForwardingHandler(IHttpContextAccessor httpContextAccessor)
    : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(authorization) && request.Headers.Authorization is null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
