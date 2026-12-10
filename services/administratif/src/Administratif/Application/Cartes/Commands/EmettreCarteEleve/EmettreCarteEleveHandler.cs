using Administratif.Application.Abstractions;
using Administratif.Domain.Cartes;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Commands.EmettreCarteEleve;

internal sealed class EmettreCarteEleveHandler(ICarteRepository cartes, IUtilisateurCourant courant, TimeProvider temps) : ICommandHandler<EmettreCarteEleveCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EmettreCarteEleveCommand request, CancellationToken cancellationToken)
    {
        var existante = await cartes.DeLEleveAsync(request.EleveId, request.AnneeScolaireId, cancellationToken);
        if (existante is not null)
        {
            var reemission = existante.Reemettre(request.Photo, temps);
            return reemission.IsSuccess ? existante.Id.Value : reemission.Error;
        }

        var carte = CarteEleve.Emettre(new EcoleId(courant.RequireEcoleId()), request.EleveId, request.AnneeScolaireId, request.Photo, temps);
        if (carte.IsFailure)
        {
            return carte.Error;
        }

        cartes.Add(carte.Value);
        return carte.Value.Id.Value;
    }
}
