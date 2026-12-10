using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Programme;

namespace Evaluation.Tests.Application.Fakes;

public sealed class PlansEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<PlanEvaluation, PlanEvaluationId>(u), IPlanEvaluationRepository
{
    public Task<PlanEvaluation?> PourAsync(Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(p => p.AnneeScolaire == anneeScolaire && p.Niveau == niveau && p.Serie == serie).SingleOrDefault());
}
