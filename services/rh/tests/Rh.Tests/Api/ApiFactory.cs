using BuildingBlocks.Persistence;
using Rh.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Rh.Tests.Api;

/// <summary>Api réelle sur un PostgreSQL Testcontainers ; Kafka désactivé (relais et consommateur).</summary>
public sealed class ApiFactory : WebApplicationFactory<AssemblyMarker>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        // Pas de migration au démarrage : le test joue le rôle du job de migration.
        await Services.MigrerAsync<RhDbContext>();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting($"ConnectionStrings:{Rh.Infrastructure.DependencyInjection.DatabaseConnectionName}", _postgres.GetConnectionString());
        builder.UseSetting("ConnectionStrings:kafka", "localhost:9092");
        builder.UseSetting("Messaging:EnableRelay", "false");
        builder.UseSetting("Messaging:EnableConsumer", "false");
        builder.UseSetting("Taches:Actives", "false");
        builder.UseSetting(Rh.Infrastructure.Securite.ChiffrementMontants.CleConfiguration, Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));
    }
}
