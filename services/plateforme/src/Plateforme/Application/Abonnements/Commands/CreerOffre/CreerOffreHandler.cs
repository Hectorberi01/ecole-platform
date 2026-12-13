using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Application.Abonnements.Commands.CreerOffre;

internal sealed class CreerOffreHandler(IOffreRepository offres) : ICommandHandler<CreerOffreCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreerOffreCommand request, CancellationToken cancellationToken)
    {
        if (await offres.ParNomAsync(request.Nom.Trim(), cancellationToken) is { } existante)
        {
            return existante.Id.Value;
        }

        var prix = PrixParEleve.Depuis(Money.FromXof(request.PrixParEleve));
        var quota = QuotaSmsInclus.Depuis(request.QuotaSmsMensuel);
        if (prix.IsFailure || quota.IsFailure)
        {
            return prix.IsFailure ? prix.Error : quota.Error;
        }

        var offre = Offre.Creer(request.Nom, prix.Value, quota.Value);
        if (offre.IsFailure)
        {
            return offre.Error;
        }

        offres.Add(offre.Value);
        return offre.Value.Id.Value;
    }
}
