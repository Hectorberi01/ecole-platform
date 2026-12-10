namespace Rh.Contracts.V1;

/// <summary>Topic conge : Type = Annuel, Maladie, Maternite... (sans motif médical).</summary>
public sealed record CongeAccorde(Guid CongeId, Guid EmployeId, string Type, DateOnly Debut, DateOnly Fin);
