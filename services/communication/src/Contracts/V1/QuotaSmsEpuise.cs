namespace Communication.Contracts.V1;

/// <summary>Topic quota-sms : prévenir l'école de racheter des crédits.</summary>
public sealed record QuotaSmsEpuise(Guid QuotaSmsId, DateTimeOffset EpuiseLe);
