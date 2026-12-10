using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;

/// <summary>Matières, coefficients et poids des types d'évaluation (en %, total 100) d'un niveau, créé ou mis à jour.</summary>
[Autoriser(Roles.Censeur)]
public sealed record DefinirPlanEvaluationCommand(
    Guid ClasseId, IReadOnlyList<MatiereSaisie> Matieres, int PoidsInterrogations, int PoidsDevoirs, int PoidsCompositions)
    : ICommand<Result<Guid>>;
