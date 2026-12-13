using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Bulletins.Queries.EtatBulletins;

internal sealed class EtatBulletinsHandler(ILecteurEvaluation lecteur) : IQueryHandler<EtatBulletinsQuery, Result<IReadOnlyList<EtatBulletinsClasseDto>>>
{
    public async Task<Result<IReadOnlyList<EtatBulletinsClasseDto>>> Handle(EtatBulletinsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.EtatBulletinsAsync(request.PeriodeId, cancellationToken));
}
