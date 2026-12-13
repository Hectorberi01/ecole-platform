using System.Collections.Concurrent;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Adapters.Taches;
using BuildingBlocks.Application;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Persistence;
using BuildingBlocks.Persistence.Socle;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Testcontainers.MsSql;
using Testcontainers.Redis;

namespace BuildingBlocks.IntegrationTests;

/// <summary>SQL Server, Redis et MinIO réels ; Quartz en cluster sur SQL Server.</summary>
public sealed class AdaptateursFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = SqlServerDeTest.Creer();
    private readonly RedisContainer _redis = new RedisBuilder("redis:7-alpine").Build();
    private const string CleMinio = "ecole-test";
    private const string SecretMinio = "secret-de-test-minio";

    // Silo : fork maintenu de MinIO, compatible S3 (les images minio/minio ne sont plus publiées).
    private readonly IContainer _minio = new ContainerBuilder("docker.io/pgsty/silo:RELEASE.2026-10-26T00-00-00Z")
        .WithEnvironment("MINIO_ROOT_USER", CleMinio)
        .WithEnvironment("MINIO_ROOT_PASSWORD", SecretMinio)
        .WithCommand("server", "/data")
        .WithPortBinding(9000, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPath("/minio/health/live").ForPort(9000)))
        .Build();

    public static readonly ConcurrentBag<DateTimeOffset> Battements = [];

    public IHost Host { get; private set; } = null!;

    private string ChaineConnexion => SqlServerDeTest.ChaineConnexion(_sqlServer, "adaptateurs_db");

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_sqlServer.StartAsync(), _redis.StartAsync(), _minio.StartAsync());
        var builder = Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["ConnectionStrings:test"] = ChaineConnexion,
            ["ConnectionStrings:redis"] = _redis.GetConnectionString(),
            ["Stockage:Url"] = $"http://{_minio.Hostname}:{_minio.GetMappedPublicPort(9000)}",
            ["Stockage:CleAcces"] = CleMinio,
            ["Stockage:CleSecrete"] = SecretMinio,
        });
        builder.Services.AddMediator(typeof(AdaptateursFixture).Assembly);
        builder.Services.AddTenancy(builder.Configuration);
        builder.Services.AddScoped<IUtilisateurCourant, UtilisateurSysteme>();
        builder.Services.AddEcoleDbContext<TestDbContext>("test");
        builder.Services.AddRedisEcole(builder.Configuration);
        builder.Services.AddStockageObjets(builder.Configuration, "administratif", verrouillageAnnees: 1);
        builder.Services.AddEcoleTaches<TestDbContext>(builder.Configuration, "test", "test", t => t
            .ParEcole("noter-ecole", "0 0 3 * * ?", (sender, instant, ct) => sender.Send(new NoterEcole(instant), ct))
            .Systeme("battement", "* * * * * ?", (_, instant, _) =>
            {
                Battements.Add(instant);
                return Task.CompletedTask;
            }));
        Host = builder.Build();

        await using (var scope = Host.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            await db.Database.EnsureCreatedAsync();
            foreach (var etape in scope.ServiceProvider.GetServices<IEtapeMigration>())
            {
                await etape.ExecuterAsync(ChaineConnexion, CancellationToken.None);
                await etape.ExecuterAsync(ChaineConnexion, CancellationToken.None);
            }
        }

        await Host.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Host.StopAsync();
        Host.Dispose();
        await Task.WhenAll(_sqlServer.DisposeAsync().AsTask(), _redis.DisposeAsync().AsTask(), _minio.DisposeAsync().AsTask());
    }

    public AsyncServiceScope Scope(Guid? ecole = null)
    {
        var scope = Host.Services.CreateAsyncScope();
        if (ecole is { } id)
        {
            scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(id);
        }

        return scope;
    }
}
