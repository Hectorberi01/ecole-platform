namespace Finance.Contracts.V1;

/// <summary>Topic ecriture.</summary>
public sealed record EcritureEnregistree(Guid EcritureId, DateOnly Date, long Montant, string Devise, string Reference);
