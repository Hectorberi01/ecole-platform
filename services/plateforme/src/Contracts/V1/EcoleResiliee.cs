namespace Plateforme.Contracts.V1;

/// <summary>Topic ecole-cliente : fin de contrat, définitive.</summary>
public sealed record EcoleResiliee(Guid EcoleId, DateTimeOffset ResilieeLe);
