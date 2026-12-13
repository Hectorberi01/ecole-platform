namespace Rh.Application.Affectations.Queries.ListeAffectations;

/// <summary>Matiere : code commun à RH, Évaluation et Vie scolaire (MATH, FRA...).</summary>
public sealed record AffectationDto(Guid Id, Guid EmployeId, Guid ClasseId, string Matiere, Guid AnneeScolaireId);
