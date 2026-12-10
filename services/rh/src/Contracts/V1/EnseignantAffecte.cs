namespace Rh.Contracts.V1;

/// <summary>Topic affectation : seul cet enseignant saisit les notes de la matière dans la classe (EV-02).</summary>
public sealed record EnseignantAffecte(Guid AffectationId, Guid EmployeId, Guid? UtilisateurId, Guid ClasseId, string Matiere, Guid AnneeScolaireId, DateTimeOffset AffecteLe);
