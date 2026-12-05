using System.Diagnostics;

namespace ec.edu.espe.trackfast.Clients;

/// <summary>
/// Propaga el identificador de correlación de la petición entrante hacia las
/// llamadas HTTP que este microservicio hace a otros servicios.
/// </summary>
public sealed class CorrelationIdHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    public const string HeaderName = "X-Correlation-Id";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Headers.Contains(HeaderName))
        {
            var correlationId = httpContextAccessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault()
                ?? Activity.Current?.TraceId.ToString()
                ?? Guid.NewGuid().ToString("N");
            request.Headers.TryAddWithoutValidation(HeaderName, correlationId);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
