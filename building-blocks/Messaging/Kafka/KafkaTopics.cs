namespace BuildingBlocks.Messaging.Kafka;

public static class KafkaTopics
{
    public const string SuffixeNouvelleTentative = ".retry";

    /// <summary>Topic des nouvelles tentatives d'un topic consommé (délai croissant porté par les en-têtes).</summary>
    public static string Retry(string topic) => $"{topic}{SuffixeNouvelleTentative}";

    public static bool EstRetry(string topic) => topic.EndsWith(SuffixeNouvelleTentative, StringComparison.Ordinal);

    /// <summary>Topic des messages en échec définitif.</summary>
    public static string DeadLetter(string topic) => $"{topic}.dlq";
}
