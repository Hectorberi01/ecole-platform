using BuildingBlocks.Domain;

namespace Finance.Domain.Depenses;

public sealed record BudgetDepasse(BudgetId BudgetId, CategorieDepense Categorie, Money Plafond, Money Consomme, DateTimeOffset OccurredAt) : IDomainEvent;
