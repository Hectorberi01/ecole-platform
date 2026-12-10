using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;

namespace Rh.Application.Paie.Commands.AccorderAvance;

internal sealed class AccorderAvanceHandler(IPeriodeDePaieRepository periodes) : ICommandHandler<AccorderAvanceCommand, Result>
{
    public async Task<Result> Handle(AccorderAvanceCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = mois.IsSuccess ? await periodes.PourAsync(mois.Value, cancellationToken) : null;
        return periode is null
            ? Result.Failure(RhErrors.PaieIntrouvable)
            : periode.AccorderAvance(new EmployeId(request.EmployeId), Money.FromXof(request.Montant), request.Versee);
    }
}
