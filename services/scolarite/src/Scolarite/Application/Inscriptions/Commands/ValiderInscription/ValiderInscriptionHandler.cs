using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Inscriptions;

namespace Scolarite.Application.Inscriptions.Commands.ValiderInscription;

internal sealed class ValiderInscriptionHandler(IInscriptionRepository inscriptions, TimeProvider temps) : ICommandHandler<ValiderInscriptionCommand, Result>
{
    public async Task<Result> Handle(ValiderInscriptionCommand request, CancellationToken cancellationToken)
    {
        var inscription = await inscriptions.GetAsync(new InscriptionId(request.InscriptionId), cancellationToken);
        if (inscription is null)
        {
            return Result.Failure(ScolariteErrors.InscriptionIntrouvable);
        }

        return inscription.Statut == StatutInscription.Validee ? Result.Success() : inscription.Valider(temps);
    }
}
