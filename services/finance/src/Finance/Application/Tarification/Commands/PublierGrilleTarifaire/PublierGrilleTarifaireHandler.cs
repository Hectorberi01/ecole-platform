using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Tarification.Commands.PublierGrilleTarifaire;

internal sealed class PublierGrilleTarifaireHandler(IGrilleTarifaireRepository grilles, TimeProvider temps) : ICommandHandler<PublierGrilleTarifaireCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(PublierGrilleTarifaireCommand request, CancellationToken cancellationToken)
    {
        var grille = await grilles.BrouillonPourAsync(request.AnneeScolaireId, request.Niveau.Trim(), cancellationToken);
        if (grille is null)
        {
            return FinanceErrors.GrilleIntrouvable;
        }

        var publication = grille.Publier(temps);
        return publication.IsSuccess ? grille.Id.Value : publication.Error;
    }
}
