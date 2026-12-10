namespace Finance.Contracts.V1;

/// <summary>Topic depense.</summary>
public sealed record DepenseEnregistree(Guid DepenseId, string Categorie, long Montant, string Devise, DateOnly Date);
