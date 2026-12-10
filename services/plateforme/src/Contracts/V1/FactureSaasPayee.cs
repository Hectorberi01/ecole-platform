namespace Plateforme.Contracts.V1;

/// <summary>Topic facture-saas.</summary>
public sealed record FactureSaasPayee(Guid FactureId, Guid EcoleId, DateTimeOffset PayeeLe);
