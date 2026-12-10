using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;
using Plateforme.Domain.CreditsSms;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Application.Abonnements.Commands.ActiverAbonnement;

internal sealed class ActiverAbonnementHandler(
    IEcoleClienteRepository ecoles,
    IOffreRepository offres,
    IAbonnementRepository abonnements,
    IPortefeuilleSmsRepository portefeuilles,
    TimeProvider temps) : ICommandHandler<ActiverAbonnementCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(ActiverAbonnementCommand request, CancellationToken cancellationToken)
    {
        var id = new EcoleId(request.EcoleId);
        var ecole = await ecoles.GetAsync(id, cancellationToken);
        if (ecole is null)
        {
            return PlateformeErrors.EcoleIntrouvable;
        }

        var offre = await offres.GetAsync(new OffreId(request.OffreId), cancellationToken);
        if (offre is null)
        {
            return PlateformeErrors.OffreIntrouvable;
        }

        if (await abonnements.EnCoursAsync(id, cancellationToken) is not null)
        {
            return PlateformeErrors.AbonnementEnCours;
        }

        var activation = ecole.Statut == StatutEcoleCliente.Suspendue ? ecole.Reactiver(temps) : ecole.Activer(temps);
        if (activation.IsFailure)
        {
            return activation.Error;
        }

        var abonnement = Abonnement.Souscrire(id, offre, PeriodeAbonnement.UnAn(request.Debut), temps);
        if (abonnement.IsFailure)
        {
            return abonnement.Error;
        }

        abonnements.Add(abonnement.Value);
        if (await portefeuilles.DeLEcoleAsync(id, cancellationToken) is null)
        {
            portefeuilles.Add(PortefeuilleSms.Ouvrir(id, SeuilAlerte.ParDefaut));
        }

        return abonnement.Value.Id.Value;
    }
}
