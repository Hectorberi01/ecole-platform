namespace Evaluation.Application.Programme.Queries.ListerPlans;

/// <summary>Poids des types d'évaluation en pourcentage (total 100).</summary>
public sealed record PlanDto(Guid Id, Guid AnneeScolaireId, string Niveau, string? Serie, IReadOnlyList<MatierePlanDto> Matieres, int PoidsInterrogations, int PoidsDevoirs, int PoidsCompositions);
