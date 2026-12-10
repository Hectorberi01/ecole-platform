using System.Text.Json;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Messaging;
using BuildingBlocks.Messaging.Inbox;

namespace BuildingBlocks.UnitTests;

public sealed class EnvelopeTests
{
    [Fact]
    public void L_enveloppe_respecte_exactement_le_contrat_json()
    {
        var envelope = new EventEnvelope(
            Guid.CreateVersion7(), "scolarite.eleve-inscrit", 1, new DateTime(2026, 9, 1, 8, 0, 0, DateTimeKind.Utc),
            Guid.CreateVersion7(), "scolarite", "corr-1", null, "user-1", EnvelopeSerializer.ToElement(new { Montant = 25_000L }));

        using var json = JsonDocument.Parse(EnvelopeSerializer.Serialize(envelope));
        var names = json.RootElement.EnumerateObject().Select(p => p.Name).ToArray();

        names.ShouldBe(["eventId", "eventType", "eventVersion", "occurredAt", "tenantId", "source", "correlationId", "causationId", "actorId", "data"]);
        json.RootElement.GetProperty("occurredAt").GetString().ShouldBe("2026-09-01T08:00:00Z");
        json.RootElement.GetProperty("data").GetProperty("montant").GetInt64().ShouldBe(25_000);
        EnvelopeSerializer.Deserialize(json.RootElement.GetRawText()).EventId.ShouldBe(envelope.EventId);
    }

    [Fact]
    public void Le_registre_trouve_l_abonnement_par_topic_type_et_version()
    {
        var descriptor = new IntegrationEventDescriptor("scolarite.eleve.v1", "scolarite.eleve-inscrit", 1);
        var registry = new SubscriptionRegistry().Subscribe<string>(descriptor);

        registry.Find("scolarite.eleve.v1", "scolarite.eleve-inscrit", 1).ShouldNotBeNull();
        registry.Find("scolarite.eleve.v1", "scolarite.eleve-inscrit", 2).ShouldBeNull();
        registry.SubscribedTopics.ShouldBe(["scolarite.eleve.v1"]);
    }
}
