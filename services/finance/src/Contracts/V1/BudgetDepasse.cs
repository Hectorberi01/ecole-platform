namespace Finance.Contracts.V1;

/// <summary>Topic budget.</summary>
public sealed record BudgetDepasse(Guid BudgetId, string Categorie, long Plafond, long Consomme, string Devise, DateTimeOffset DepasseLe);
