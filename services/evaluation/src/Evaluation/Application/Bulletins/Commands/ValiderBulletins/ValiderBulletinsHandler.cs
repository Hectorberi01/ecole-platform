using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Application.Bulletins.Commands.ValiderBulletins;

internal sealed class ValiderBulletinsHandler(IBulletinRepository bulletins, IUtilisateurCourant courant, TimeProvider temps) : ICommandHandler<ValiderBulletinsCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ValiderBulletinsCommand request, CancellationToken cancellationToken)
    {
        var aValider = (await bulletins.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken)).Where(b => b.Statut == StatutBulletin.Brouillon).ToList();
        foreach (var bulletin in aValider)
        {
            var validation = bulletin.Valider(courant.RequireId(), temps);
            if (validation.IsFailure)
            {
                return validation.Error;
            }
        }

        return aValider.Count;
    }
}
