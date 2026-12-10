using BuildingBlocks.Domain;

namespace Finance.Domain.Depenses;

public sealed record DepenseEnregistree(DepenseId DepenseId, CategorieDepense Categorie, Money Montant, DateOnly Date, DateTimeOffset OccurredAt) : IDomainEvent;
