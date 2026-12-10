using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Paie.Commands.MarquerPaiePayee;

internal sealed class MarquerPaiePayeeHandler(IPeriodeDePaieRepository periodes, TimeProvider temps) : ICommandHandler<MarquerPaiePayeeCommand, Result>
{
    public async Task<Result> Handle(MarquerPaiePayeeCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = mois.IsSuccess ? await periodes.PourAsync(mois.Value, cancellationToken) : null;
        return periode is null ? Result.Failure(RhErrors.PaieIntrouvable) : periode.MarquerPayee(temps);
    }
}
