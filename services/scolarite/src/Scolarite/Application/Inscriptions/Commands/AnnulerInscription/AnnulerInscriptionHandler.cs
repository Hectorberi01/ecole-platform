using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Inscriptions;

namespace Scolarite.Application.Inscriptions.Commands.AnnulerInscription;

internal sealed class AnnulerInscriptionHandler(IInscriptionRepository inscriptions, TimeProvider temps) : ICommandHandler<AnnulerInscriptionCommand, Result>
{
    public async Task<Result> Handle(AnnulerInscriptionCommand request, CancellationToken cancellationToken)
    {
        var inscription = await inscriptions.GetAsync(new InscriptionId(request.InscriptionId), cancellationToken);
        return inscription is null ? Result.Failure(ScolariteErrors.InscriptionIntrouvable) : inscription.Annuler(request.Motif, temps);
    }
}
