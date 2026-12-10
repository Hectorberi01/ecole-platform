using System.Text.Json;

namespace BuildingBlocks.Messaging;

public static class EnvelopeSerializer
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize(EventEnvelope envelope) => JsonSerializer.Serialize(envelope, Options);

    public static EventEnvelope Deserialize(string json) =>
        JsonSerializer.Deserialize<EventEnvelope>(json, Options) ?? throw new JsonException("Enveloppe vide.");

    public static JsonElement ToElement<TData>(TData data) => JsonSerializer.SerializeToElement(data, Options);
}
