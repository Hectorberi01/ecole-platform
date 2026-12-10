using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.CloturerAnneeScolaire;

internal sealed class CloturerAnneeScolaireHandler(IAnneeScolaireRepository annees, TimeProvider temps) : ICommandHandler<CloturerAnneeScolaireCommand, Result>
{
    public async Task<Result> Handle(CloturerAnneeScolaireCommand request, CancellationToken cancellationToken)
    {
        var annee = await annees.GetAsync(new AnneeScolaireId(request.AnneeScolaireId), cancellationToken);
        return annee is null ? Result.Failure(ScolariteErrors.AnneeIntrouvable) : annee.Cloturer(temps);
    }
}
