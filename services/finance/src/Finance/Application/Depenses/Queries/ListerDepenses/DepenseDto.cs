namespace Finance.Application.Depenses.Queries.ListerDepenses;

/// <summary>Montant en XOF.</summary>
public sealed record DepenseDto(Guid Id, DateOnly Date, string Categorie, string Libelle, long Montant, string? Justificatif, Guid? FournisseurId);
