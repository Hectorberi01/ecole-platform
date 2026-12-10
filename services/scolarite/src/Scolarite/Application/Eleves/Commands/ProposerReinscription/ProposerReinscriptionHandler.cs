using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Commands.ProposerReinscription;

internal sealed class ProposerReinscriptionHandler(IEleveRepository eleves, TimeProvider temps) : ICommandHandler<ProposerReinscriptionCommand, Result>
{
    public async Task<Result> Handle(ProposerReinscriptionCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        eleve.ProposerReinscription(request.Redouble, temps);
        return Result.Success();
    }
}
