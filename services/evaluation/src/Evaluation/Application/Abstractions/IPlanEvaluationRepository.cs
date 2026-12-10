using Evaluation.Domain.Programme;

namespace Evaluation.Application.Abstractions;

/// <summary>Dépôts de l'école courante.</summary>
public interface IPlanEvaluationRepository
{
    void Add(PlanEvaluation plan);

    Task<PlanEvaluation?> PourAsync(Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken);
}
