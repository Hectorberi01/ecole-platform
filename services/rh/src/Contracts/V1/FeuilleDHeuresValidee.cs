namespace Rh.Contracts.V1;

/// <summary>Topic feuille-heures.</summary>
public sealed record FeuilleDHeuresValidee(Guid FeuilleId, Guid EmployeId, int Annee, int Mois, int Minutes);
