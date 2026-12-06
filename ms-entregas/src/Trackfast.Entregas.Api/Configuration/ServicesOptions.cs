namespace ec.edu.espe.trackfast.Configuration;

public sealed class ServicesOptions
{
    public ServiceEndpoint Info { get; set; } = new();
}

public sealed class ServiceEndpoint
{
    public string BaseUrl { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 5;
}
