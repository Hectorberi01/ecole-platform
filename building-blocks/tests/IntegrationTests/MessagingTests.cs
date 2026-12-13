using System.Diagnostics;
using System.Text;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using BuildingBlocks.Messaging;
using BuildingBlocks.Messaging.Inbox;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Messaging.Outbox;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.IntegrationTests;

public sealed class MessagingTests(MessagingFixture fixture) : IClassFixture<MessagingFixture>
{
    private static readonly ActivitySource TestSource = new("Ecole.Tests");

    [Fact]
    public async Task L_outbox_est_ecrite_avec_l_agregat_puis_relayee_sur_kafka_avec_l_enveloppe_et_les_en_tetes()
    {
        var tenant = Guid.CreateVersion7();
        using var request = TestSource.StartActivity("requete-http");
        Cours cours;
        await using (var scope = fixture.ScopeFor(tenant))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            cours = Cours.Creer(tenant, "Mathématiques");
            db.Cours.Add(cours);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            var outbox = await db.Set<OutboxMessage>().AsNoTracking().SingleAsync(m => m.MessageKey == cours.Id.ToString(), TestContext.Current.CancellationToken);
            outbox.Topic.ShouldBe("test.cours.v1");
            outbox.TenantId.ShouldBe(tenant);
        }

        var message = ConsumeOne("test.cours.v1", cours.Id.ToString());

        Header(message, MessageHeaders.TenantId).ShouldBe(tenant.ToString());
        Header(message, MessageHeaders.EventType).ShouldBe("test.cours-cree");
        Header(message, MessageHeaders.EventVersion).ShouldBe("1");
        Header(message, MessageHeaders.ContentType).ShouldBe("application/json");
        Header(message, MessageHeaders.TraceParent).ShouldContain(request!.TraceId.ToString());

        var envelope = EnvelopeSerializer.Deserialize(message.Value);
        envelope.TenantId.ShouldBe(tenant);
        envelope.Source.ShouldBe("test-service");
        envelope.EventId.Version.ShouldBe(7);
        envelope.Data.GetProperty("nom").GetString().ShouldBe("Mathématiques");
    }

    [Fact]
    public async Task Un_message_rejoue_deux_fois_n_est_traite_qu_une_fois()
    {
        var tenant = Guid.CreateVersion7();
        var coursId = Guid.CreateVersion7();
        var envelope = new EventEnvelope(Guid.CreateVersion7(), "test.cours-cree", 1, DateTime.UtcNow, tenant, "autre-service", "corr", null, null,
            EnvelopeSerializer.ToElement(new CoursCreeV1(coursId, "Physique")));

        await ProduceAsync("test.cours.v1", coursId.ToString(), EnvelopeSerializer.Serialize(envelope));
        await ProduceAsync("test.cours.v1", coursId.ToString(), EnvelopeSerializer.Serialize(envelope));

        (await MessagingFixture.EventuallyAsync(async () => await CountReceptionsAsync(tenant, coursId) == 1)).ShouldBeTrue();
        await Task.Delay(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
        (await CountReceptionsAsync(tenant, coursId)).ShouldBe(1);
    }

    [Fact]
    public async Task Un_message_en_echec_part_en_dlq_apres_les_nouvelles_tentatives()
    {
        var key = Guid.CreateVersion7().ToString();
        var envelope = new EventEnvelope(Guid.CreateVersion7(), "test.echec", 1, DateTime.UtcNow, Guid.CreateVersion7(), "autre-service", "corr", null, null,
            EnvelopeSerializer.ToElement(new EchecV1("panne simulée")));

        await ProduceAsync("test.echec.v1", key, EnvelopeSerializer.Serialize(envelope));

        var dead = ConsumeOne("test.echec.v1.dlq", key);
        Header(dead, MessageHeaders.Error).ShouldBe("panne simulée");
        Header(dead, MessageHeaders.OriginalTopic).ShouldBe("test.echec.v1");
    }

    [Fact]
    public async Task La_relecture_reconstruit_les_donnees_d_un_tenant_sans_toucher_aux_autres()
    {
        var (tenant, autre) = (Guid.CreateVersion7(), Guid.CreateVersion7());
        var (cours, coursAutre) = (Guid.CreateVersion7(), Guid.CreateVersion7());
        await ProduceAsync("test.cours.v1", cours.ToString(), Enveloppe(tenant, cours));
        await ProduceAsync("test.cours.v1", coursAutre.ToString(), Enveloppe(autre, coursAutre));
        (await MessagingFixture.EventuallyAsync(async () => await CountReceptionsAsync(tenant, cours) == 1 && await CountReceptionsAsync(autre, coursAutre) == 1)).ShouldBeTrue();
        await using (var scope = fixture.ScopeFor(tenant))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            await db.Receptions.ExecuteDeleteAsync(TestContext.Current.CancellationToken);
            await db.Set<InboxMessage>().Where(m => m.TenantId == tenant).ExecuteDeleteAsync(TestContext.Current.CancellationToken);
        }

        var relecteur = fixture.Host.Services.GetRequiredService<RelecteurEvenements<TestDbContext>>();
        var bilan = await relecteur.RelireAsync(e => e.TenantId == tenant, null, TestContext.Current.CancellationToken);

        bilan.Complete.ShouldBeTrue();
        bilan.Traites.ShouldBe(1);
        (await CountReceptionsAsync(tenant, cours)).ShouldBe(1);
        (await CountReceptionsAsync(autre, coursAutre)).ShouldBe(1);
    }

    [Fact]
    public async Task Les_topics_gardent_les_evenements_400_jours_les_nouvelles_tentatives_7_jours_sauf_retention_propre()
    {
        using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = fixture.KafkaBootstrap }).Build();

        var configs = await admin.DescribeConfigsAsync(
            new[] { "test.cours.v1", "test.cours.v1.dlq", "test.cours.v1.retry", "test.echec.v1", "test.echec.v1.retry" }
                .Select(t => new ConfigResource { Type = ResourceType.Topic, Name = t }));

        var (jours400, jours7, heure) = ($"{(long)TimeSpan.FromDays(400).TotalMilliseconds}", $"{(long)TimeSpan.FromDays(7).TotalMilliseconds}", $"{(long)TimeSpan.FromHours(1).TotalMilliseconds}");
        configs.Select(c => c.Entries["retention.ms"].Value).ShouldBe([jours400, jours400, jours7, heure, heure]);
    }

    private static string Enveloppe(Guid tenant, Guid cours) => EnvelopeSerializer.Serialize(new EventEnvelope(
        Guid.CreateVersion7(), "test.cours-cree", 1, DateTime.UtcNow, tenant, "autre-service", "corr", null, null, EnvelopeSerializer.ToElement(new CoursCreeV1(cours, "Histoire"))));

    [Fact]
    public async Task Le_filtre_ef_isole_les_tenants()
    {
        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        await AddCoursAsync(tenantA, "Français A");
        await AddCoursAsync(tenantB, "Français B");

        await using var scope = fixture.ScopeFor(tenantA);
        var noms = await scope.ServiceProvider.GetRequiredService<TestDbContext>().Cours.Select(c => c.Nom).ToListAsync(TestContext.Current.CancellationToken);

        noms.ShouldContain("Français A");
        noms.ShouldNotContain("Français B");
    }

    [Fact]
    public async Task Une_entite_d_un_autre_tenant_ne_peut_pas_etre_ecrite()
    {
        await using var scope = fixture.ScopeFor(Guid.CreateVersion7());
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        db.Cours.Add(Cours.Creer(Guid.CreateVersion7(), "Intrus"));

        await Should.ThrowAsync<InvalidOperationException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task La_rls_sql_server_isole_les_tenants_pour_un_utilisateur_applicatif()
    {
        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        await AddCoursAsync(tenantA, "SVT A");
        await AddCoursAsync(tenantB, "SVT B");

        await using (var admin = new SqlConnection(fixture.SqlServerConnectionString))
        {
            await admin.OpenAsync(TestContext.Current.CancellationToken);
            await using var create = new SqlCommand(
                """
                IF SUSER_ID(N'ecole_app') IS NULL CREATE LOGIN ecole_app WITH PASSWORD = N'Ecole_app_2026!', CHECK_POLICY = OFF;
                IF DATABASE_PRINCIPAL_ID(N'ecole_app') IS NULL CREATE USER ecole_app FOR LOGIN ecole_app;
                GRANT SELECT, INSERT ON dbo.cours TO ecole_app;
                """,
                admin);
            await create.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        var appConnection = new SqlConnectionStringBuilder(fixture.SqlServerConnectionString) { UserID = "ecole_app", Password = "Ecole_app_2026!" }.ConnectionString;
        await using var connection = new SqlConnection(appConnection);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        (await ScalarAsync(connection, "SELECT COUNT_BIG(*) FROM cours")).ShouldBe(0L);

        await using (var set = new SqlCommand("EXEC sp_set_session_context @key = N'tenant_id', @value = @tenant", connection))
        {
            set.Parameters.AddWithValue("@tenant", tenantA);
            await set.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        (await ScalarAsync(connection, $"SELECT COUNT_BIG(*) FROM cours WHERE tenant_id = '{tenantB}'")).ShouldBe(0L);
        (await ScalarAsync(connection, $"SELECT COUNT_BIG(*) FROM cours WHERE tenant_id = '{tenantA}'")).ShouldBe(1L);

#pragma warning disable CA2100 // Identifiants générés par le test.
        await using var insert = new SqlCommand($"INSERT INTO cours (id, tenant_id, nom) VALUES ('{Guid.CreateVersion7()}', '{tenantB}', N'Intrus')", connection);
#pragma warning restore CA2100
        await Should.ThrowAsync<SqlException>(() => insert.ExecuteNonQueryAsync(TestContext.Current.CancellationToken));
    }

    private async Task AddCoursAsync(Guid tenant, string nom)
    {
        await using var scope = fixture.ScopeFor(tenant);
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        db.Cours.Add(Cours.Creer(tenant, nom));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    private async Task<int> CountReceptionsAsync(Guid tenant, Guid coursId)
    {
        await using var scope = fixture.ScopeFor(tenant);
        return await scope.ServiceProvider.GetRequiredService<TestDbContext>().Receptions.CountAsync(r => r.CoursId == coursId);
    }

    private static async Task<long> ScalarAsync(SqlConnection connection, string sql)
    {
#pragma warning disable CA2100 // Requêtes de test, identifiants générés par le test.
        await using var command = new SqlCommand(sql, connection);
#pragma warning restore CA2100
        return (long)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    private async Task ProduceAsync(string topic, string key, string value)
    {
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig { BootstrapServers = fixture.KafkaBootstrap }).Build();
        await producer.ProduceAsync(topic, new Message<string, string> { Key = key, Value = value, Headers = [] }, TestContext.Current.CancellationToken);
    }

    private Message<string, string> ConsumeOne(string topic, string key)
    {
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = fixture.KafkaBootstrap,
            GroupId = $"test-{Guid.CreateVersion7()}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
        }).Build();
        consumer.Subscribe(topic);
        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline)
        {
            var result = consumer.Consume(TimeSpan.FromMilliseconds(500));
            if (result?.Message.Key == key)
            {
                return result.Message;
            }
        }

        throw new TimeoutException($"Aucun message {key} sur {topic}.");
    }

    private static string Header(Message<string, string> message, string name) =>
        Encoding.UTF8.GetString(message.Headers.GetLastBytes(name));
}
