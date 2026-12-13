using System.Diagnostics;
using BuildingBlocks.Application;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.Kafka;
using Testcontainers.MsSql;

namespace BuildingBlocks.IntegrationTests;

/// <summary>SQL Server + Kafka réels, hôte avec relais outbox et consommateur.</summary>
public sealed class MessagingFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = SqlServerDeTest.Creer();
    private readonly KafkaContainer _kafka = new KafkaBuilder("confluentinc/cp-kafka:7.7.1").Build();
    private readonly ActivityListener _listener = new()
    {
        ShouldListenTo = _ => true,
        Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
    };

    public IHost Host { get; private set; } = null!;

    public string SqlServerConnectionString => SqlServerDeTest.ChaineConnexion(_sqlServer, "messaging_db");

    public string KafkaBootstrap => _kafka.GetBootstrapAddress();

    public async ValueTask InitializeAsync()
    {
        ActivitySource.AddActivityListener(_listener);
        await Task.WhenAll(_sqlServer.StartAsync(), _kafka.StartAsync());

        var builder = Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["ConnectionStrings:test"] = SqlServerConnectionString,
            ["ConnectionStrings:kafka"] = KafkaBootstrap,
            ["Messaging:ServiceName"] = "test-service",
            ["Messaging:OutboxPollingInterval"] = "00:00:00.100",
            ["Messaging:RetryBaseDelay"] = "00:00:00.050",
            ["Messaging:TopicPartitions"] = "1",
        });
        builder.Services.AddMediator(typeof(MessagingFixture).Assembly);
        builder.Services.AddTenancy(builder.Configuration);
        builder.Services.AddEcoleDbContext<TestDbContext>("test");
        builder.Services.AddEcoleMessaging<TestDbContext>(builder.Configuration, r => r
            .Publishes(TestEvents.CoursCree)
            .Subscribe<CoursCreeV1>(TestEvents.CoursCree)
            .Subscribe<EchecV1>(TestEvents.Echec)
            .AvecRetention(TestEvents.Echec.Topic, TimeSpan.FromHours(1)));
        Host = builder.Build();

        await using (var scope = Host.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            await db.Database.EnsureCreatedAsync();
            await db.Database.ExecuteSqlRawAsync(RowLevelSecurity.SqlPredicatEcole);
            await db.Database.ExecuteSqlRawAsync(RowLevelSecurity.EnableSql("cours"));
        }

        await Host.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Host.StopAsync();
        Host.Dispose();
        _listener.Dispose();
        await _kafka.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }

    /// <summary>Scope applicatif positionné sur un tenant, comme le ferait le middleware.</summary>
    public AsyncServiceScope ScopeFor(Guid tenantId)
    {
        var scope = Host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(tenantId);
        return scope;
    }

    public static async Task<bool> EventuallyAsync(Func<Task<bool>> condition, TimeSpan? timeout = null)
    {
        var deadline = DateTime.UtcNow + (timeout ?? TimeSpan.FromSeconds(30));
        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
            {
                return true;
            }

            await Task.Delay(200);
        }

        return false;
    }
}
