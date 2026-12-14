using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;

namespace Rh.Application.Paie.Commands.RetirerElementPaie;

internal sealed class RetirerElementPaieHandler(IPeriodeDePaieRepository periodes) : ICommandHandler<RetirerElementPaieCommand, Result>
{
    public async Task<Result> Handle(RetirerElementPaieCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = mois.IsSuccess ? await periodes.PourAsync(mois.Value, cancellationToken) : null;
        return periode is null ? Result.Failure(RhErrors.PaieIntrouvable) : periode.RetirerElement(new EmployeId(request.EmployeId), request.ElementId);
    }
}
