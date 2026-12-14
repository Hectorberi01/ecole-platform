using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Bulletins.Commands.RetirerBulletinExterne;

internal sealed class RetirerBulletinExterneHandler(IBulletinRecuRepository recus) : ICommandHandler<RetirerBulletinExterneCommand, Result>
{
    public async Task<Result> Handle(RetirerBulletinExterneCommand request, CancellationToken cancellationToken)
    {
        var bulletin = await recus.GetAsync(new BulletinRecuId(request.BulletinId), cancellationToken);
        if (bulletin is null || bulletin.Eleve != request.EleveId)
        {
            return Result.Failure(EvaluationErrors.BulletinIntrouvable);
        }

        var retrait = bulletin.Retirer();
        if (retrait.IsSuccess)
        {
            recus.Remove(bulletin);
        }

        return retrait;
    }
}
