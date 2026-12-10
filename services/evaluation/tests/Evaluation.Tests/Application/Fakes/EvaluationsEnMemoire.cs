using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Tests.Application.Fakes;

public sealed class EvaluationsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<EvaluationNotee, EvaluationId>(u), IEvaluationRepository
{
    public Task<IReadOnlyList<EvaluationNotee>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Classe == classe && e.Periode == periode));
}
