namespace Plateforme.Contracts.V1;

/// <summary>Topic facture-saas.</summary>
public sealed record FactureSaasEmise(Guid FactureId, Guid EcoleId, string Numero, long Montant, string Devise, DateOnly Echeance, DateTimeOffset EmiseLe);
