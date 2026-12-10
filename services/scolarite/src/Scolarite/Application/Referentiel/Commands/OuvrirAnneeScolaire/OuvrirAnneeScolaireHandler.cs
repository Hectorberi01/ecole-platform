using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.OuvrirAnneeScolaire;

internal sealed class OuvrirAnneeScolaireHandler(IAnneeScolaireRepository annees, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<OuvrirAnneeScolaireCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(OuvrirAnneeScolaireCommand request, CancellationToken cancellationToken)
    {
        var annee = AnneeScolaire.Creer(new EcoleId(courant.RequireEcoleId()), request.Debut, request.Fin);
        if (annee.IsFailure)
        {
            return annee.Error;
        }

        var decoupage = annee.Value.DecouperEnPeriodes(request.TypePeriode.VersDomaine(), request.Periodes);
        var ouverture = decoupage.IsSuccess ? OuvertureAnneeScolaire.Ouvrir(annee.Value, await annees.DeLEcoleAsync(cancellationToken), temps) : decoupage;
        if (ouverture.IsFailure)
        {
            return ouverture.Error;
        }

        annees.Add(annee.Value);
        return annee.Value.Id.Value;
    }
}
