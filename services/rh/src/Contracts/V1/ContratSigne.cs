namespace Rh.Contracts.V1;

/// <summary>Topic contrat : Type = Titulaire, Cdd ou Vacataire. Aucun montant.</summary>
public sealed record ContratSigne(Guid ContratId, Guid EmployeId, string Type, DateOnly Debut, DateOnly? Fin);
