namespace Plateforme.Contracts.V1;

/// <summary>Topic acces-assistance.</summary>
public sealed record AccesAssistanceRevoque(Guid AccesId, Guid EcoleId, DateTimeOffset RevoqueLe);
