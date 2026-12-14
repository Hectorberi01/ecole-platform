using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;

namespace Rh.Application.Paie.Commands.AjouterElementPaie;

internal sealed class AjouterElementPaieHandler(IPeriodeDePaieRepository periodes) : ICommandHandler<AjouterElementPaieCommand, Result>
{
    public async Task<Result> Handle(AjouterElementPaieCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = mois.IsSuccess ? await periodes.PourAsync(mois.Value, cancellationToken) : null;
        if (periode is null)
        {
            return Result.Failure(RhErrors.PaieIntrouvable);
        }

        var employe = new EmployeId(request.EmployeId);
        var montant = Money.FromXof(request.Montant);
        return request.Prime ? periode.AjouterPrime(employe, request.Libelle.Trim(), montant) : periode.AjouterRetenue(employe, request.Libelle.Trim(), montant);
    }
}
