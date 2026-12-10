namespace Rh.Contracts.V1;

/// <summary>Topic employe : UtilisateurId relie l'employé à son compte (Identite). Sans nom ni salaire.</summary>
public sealed record PersonnelEmbauche(Guid EmployeId, Guid? UtilisateurId, string TypePoste, DateOnly DateEmbauche);
