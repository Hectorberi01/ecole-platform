using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using BuildingBlocks.Persistence;
using BuildingBlocks.Web.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.Kafka;
using Testcontainers.PostgreSql;

namespace Ecole.EndToEnd.Tests;

/// <summary>Scolarite et Finance réels, reliés par un vrai Kafka, chacun sur sa base PostgreSQL.</summary>
public sealed class PlatformFixture : IAsyncLifetime
{
    public const string DevSigningKey = "cle-de-developpement-des-tests-e2e-0123456789";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private readonly KafkaContainer _kafka = new KafkaBuilder("confluentinc/cp-kafka:7.7.1").Build();
    private readonly ActivityListener _listener;

    public PlatformFixture()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = _ => true,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = Activities.Add,
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public ConcurrentBag<Activity> Activities { get; } = [];

    public WebApplicationFactory<Scolarite.AssemblyMarker> Scolarite { get; private set; } = null!;

    public WebApplicationFactory<Finance.AssemblyMarker> Finance { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _kafka.StartAsync());
        Scolarite = Configure(new WebApplicationFactory<Scolarite.AssemblyMarker>(), "scolarite-db", "scolarite_db");
        Finance = Configure(new WebApplicationFactory<Finance.AssemblyMarker>(), "finance-db", "finance_db");

        // Le test joue le rôle du job de migration, puis démarre les hôtes (relais outbox, consommateur).
        await Scolarite.Services.MigrerAsync<global::Scolarite.Infrastructure.Persistence.ScolariteDbContext>();
        await Finance.Services.MigrerAsync<global::Finance.Infrastructure.Persistence.FinanceDbContext>();
        Scolarite.CreateClient().Dispose();
        Finance.CreateClient().Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await Scolarite.DisposeAsync();
        await Finance.DisposeAsync();
        _listener.Dispose();
        await _kafka.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    /// <summary>Client authentifié avec un jeton de développement (tenant + rôles).</summary>
    public HttpClient Client<TMarker>(WebApplicationFactory<TMarker> factory, Guid tenantId, params string[] roles)
        where TMarker : class
    {
        ArgumentNullException.ThrowIfNull(factory);
        var token = factory.Services.GetRequiredService<DevTokenIssuer>().Issue("utilisateur-test", "Utilisateur Test", tenantId, roles);
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private WebApplicationFactory<TMarker> Configure<TMarker>(WebApplicationFactory<TMarker> factory, string connectionName, string database)
        where TMarker : class
    {
        var connectionString = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = database }.ConnectionString;
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting($"ConnectionStrings:{connectionName}", connectionString);
            builder.UseSetting("ConnectionStrings:kafka", _kafka.GetBootstrapAddress());
            builder.UseSetting("Auth:DevSigningKey", DevSigningKey);
            builder.UseSetting("Messaging:OutboxPollingInterval", "00:00:00.100");
            builder.UseSetting("Messaging:TopicPartitions", "1");
            builder.UseSetting("Taches:Actives", "false");
        });
    }
}
