using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Commands.RetirerPhotoEleve;

internal sealed class RetirerPhotoEleveHandler(IEleveRepository eleves) : ICommandHandler<RetirerPhotoEleveCommand, Result>
{
    public async Task<Result> Handle(RetirerPhotoEleveCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        eleve.RetirerPhoto();
        return Result.Success();
    }
}
