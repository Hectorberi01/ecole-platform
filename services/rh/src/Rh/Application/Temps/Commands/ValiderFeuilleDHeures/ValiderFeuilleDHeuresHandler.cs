using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Temps;

namespace Rh.Application.Temps.Commands.ValiderFeuilleDHeures;

internal sealed class ValiderFeuilleDHeuresHandler(IFeuilleDHeuresRepository feuilles, TimeProvider temps) : ICommandHandler<ValiderFeuilleDHeuresCommand, Result>
{
    public async Task<Result> Handle(ValiderFeuilleDHeuresCommand request, CancellationToken cancellationToken)
    {
        var feuille = await feuilles.GetAsync(new FeuilleDHeuresId(request.FeuilleId), cancellationToken);
        if (feuille is null)
        {
            return Result.Failure(RhErrors.FeuilleIntrouvable);
        }

        var soumise = feuille.Statut == StatutFeuille.Brouillon ? feuille.Soumettre() : Result.Success();
        if (soumise.IsFailure)
        {
            return soumise;
        }

        return request.Valide ? feuille.Valider(temps) : feuille.Rejeter(request.MotifRejet ?? string.Empty);
    }
}
