using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Paie.Commands.ValiderPaie;

internal sealed class ValiderPaieHandler(IPeriodeDePaieRepository periodes, TimeProvider temps) : ICommandHandler<ValiderPaieCommand, Result>
{
    public async Task<Result> Handle(ValiderPaieCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = mois.IsSuccess ? await periodes.PourAsync(mois.Value, cancellationToken) : null;
        return periode is null ? Result.Failure(RhErrors.PaieIntrouvable) : periode.Valider(temps);
    }
}
