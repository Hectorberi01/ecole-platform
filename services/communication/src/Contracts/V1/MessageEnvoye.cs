namespace Communication.Contracts.V1;

/// <summary>Topic conversation : le texte reste dans Communication.</summary>
public sealed record MessageEnvoye(Guid ConversationId, Guid MessageId, Guid AuteurId, DateTimeOffset EnvoyeLe);
