namespace Plateforme.Contracts.V1;

/// <summary>Topic facture-saas.</summary>
public sealed record FactureSaasEnRetard(Guid FactureId, Guid EcoleId, long ResteDu, string Devise, DateTimeOffset EnRetardLe);
