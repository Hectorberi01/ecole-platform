namespace Rh.Contracts.V1;

/// <summary>Topic employe : Identite retire ses rôles, Evaluation et Vie scolaire ses droits.</summary>
public sealed record PersonnelSorti(Guid EmployeId, DateOnly DateSortie, Guid? UtilisateurId = null);
