namespace BuildingBlocks.Messaging;

public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    /// <summary>Nom du service : source des enveloppes et groupe de consommateurs.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Par défaut : ConnectionStrings:kafka (fourni par Aspire).</summary>
    public string? BootstrapServers { get; set; }

    public TimeSpan OutboxPollingInterval { get; set; } = TimeSpan.FromMilliseconds(500);

    public int OutboxBatchSize { get; set; } = 50;

    public int MaxRetries { get; set; } = 3;

    /// <summary>Délai avant la première nouvelle tentative (doublé ensuite), via le topic .retry.</summary>
    public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromSeconds(2);

    public bool CreateTopics { get; set; } = true;

    public int TopicPartitions { get; set; } = 3;

    /// <summary>
    /// Rétention des topics d'événements et de leurs .dlq, appliquée aussi aux topics existants. Permet de rejouer
    /// l'année scolaire en cours et la précédente (reconstruction des projections). Pas d'illimité : les événements portent des noms.
    /// </summary>
    public TimeSpan RetentionEvenements { get; set; } = TimeSpan.FromDays(400);

    /// <summary>Rétention des topics .retry.</summary>
    public TimeSpan RetentionNouvellesTentatives { get; set; } = TimeSpan.FromDays(7);

    public bool EnableRelay { get; set; } = true;

    public bool EnableConsumer { get; set; } = true;
}
