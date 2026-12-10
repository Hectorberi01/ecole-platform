using Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;

namespace Evaluation.Api.Endpoints;

/// <summary>Poids en pourcentage (total 100).</summary>
public sealed record PlanRequete(IReadOnlyList<MatiereSaisie> Matieres, int PoidsInterrogations, int PoidsDevoirs, int PoidsCompositions);
