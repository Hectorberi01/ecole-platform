using BuildingBlocks.Persistence;
using BuildingBlocks.Testing;
using VieScolaire.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;

namespace VieScolaire.Tests.Api;

/// <summary>Api réelle sur un SQL Server Testcontainers ; Kafka désactivé (relais et consommateur).</summary>
public sealed class ApiFactory : WebApplicationFactory<AssemblyMarker>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = SqlServerDeTest.Creer();

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.StartAsync();

        // Pas de migration au démarrage : le test joue le rôle du job de migration.
        await Services.MigrerAsync<VieScolaireDbContext>();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting($"ConnectionStrings:{VieScolaire.Infrastructure.DependencyInjection.DatabaseConnectionName}", SqlServerDeTest.ChaineConnexion(_sqlServer, "vie_scolaire_db"));
        builder.UseSetting("ConnectionStrings:kafka", "localhost:9092");
        builder.UseSetting("Messaging:EnableRelay", "false");
        builder.UseSetting("Messaging:EnableConsumer", "false");
        builder.UseSetting("Taches:Actives", "false");
    }
}
