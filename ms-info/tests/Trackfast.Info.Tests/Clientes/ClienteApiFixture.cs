using Testcontainers.PostgreSql;

namespace ec.edu.espe.trackfast.Tests.Clientes;

[CollectionDefinition(nameof(ClienteApiCollection))]
public sealed class ClienteApiCollection : ICollectionFixture<ClienteApiFixture>;

public sealed class ClienteApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
        .WithName($"trackfast-info-tests-{Guid.NewGuid():N}")
        .WithDatabase("trackfast_info_tests")
        .WithUsername("trackfast_tests")
        .WithPassword(Guid.NewGuid().ToString("N"))
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    public async Task InitializeAsync() => await _postgres.StartAsync();

    public async Task DisposeAsync() => await _postgres.DisposeAsync();
}
