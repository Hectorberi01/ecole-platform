using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Temps.Commands.CloturerFeuillesDHeures;

internal sealed class CloturerFeuillesDHeuresHandler(IFeuilleDHeuresRepository feuilles) : ICommandHandler<CloturerFeuillesDHeuresCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CloturerFeuillesDHeuresCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        if (mois.IsFailure)
        {
            return mois.Error;
        }

        // Une feuille vide ne peut pas être soumise : elle reste en brouillon.
        var soumises = 0;
        foreach (var feuille in await feuilles.BrouillonsAsync(mois.Value, cancellationToken))
        {
            if (feuille.Soumettre().IsSuccess)
            {
                soumises++;
            }
        }

        return soumises;
    }
}
