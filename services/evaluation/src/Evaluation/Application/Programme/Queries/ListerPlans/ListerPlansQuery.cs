using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Programme.Queries.ListerPlans;

/// <summary>Plans d'évaluation (matières, coefficients, poids) par niveau.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Enseignant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ListerPlansQuery(Guid? AnneeScolaireId = null) : IQuery<Result<IReadOnlyList<PlanDto>>>;
