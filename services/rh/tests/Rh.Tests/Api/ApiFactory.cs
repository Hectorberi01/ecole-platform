using BuildingBlocks.Persistence;
using BuildingBlocks.Testing;
using Rh.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;

namespace Rh.Tests.Api;

/// <summary>Api réelle sur un SQL Server Testcontainers ; Kafka désactivé (relais et consommateur).</summary>
public sealed class ApiFactory : WebApplicationFactory<AssemblyMarker>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = SqlServerDeTest.Creer();

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.StartAsync();

        // Pas de migration au démarrage : le test joue le rôle du job de migration.
        await Services.MigrerAsync<RhDbContext>();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting($"ConnectionStrings:{Rh.Infrastructure.DependencyInjection.DatabaseConnectionName}", SqlServerDeTest.ChaineConnexion(_sqlServer, "rh_db"));
        builder.UseSetting("ConnectionStrings:kafka", "localhost:9092");
        builder.UseSetting("Messaging:EnableRelay", "false");
        builder.UseSetting("Messaging:EnableConsumer", "false");
        builder.UseSetting("Taches:Actives", "false");
        builder.UseSetting(Rh.Infrastructure.Securite.ChiffrementMontants.CleConfiguration, Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));
    }
}
