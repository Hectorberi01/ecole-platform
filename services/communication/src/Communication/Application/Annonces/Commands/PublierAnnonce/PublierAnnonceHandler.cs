using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Domain.Annonces;

namespace Communication.Application.Annonces.Commands.PublierAnnonce;

internal sealed class PublierAnnonceHandler(IAnnonceRepository annonces, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<PublierAnnonceCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(PublierAnnonceCommand request, CancellationToken cancellationToken)
    {
        var cible = CibleAnnonce.Depuis(request.Cible.VersDomaine(), request.Classes);
        var annonce = cible.IsSuccess
            ? Annonce.Rediger(new EcoleId(courant.RequireEcoleId()), courant.RequireId(), request.Titre, request.Corps, cible.Value)
            : Result.Failure<Annonce>(cible.Error);
        var publication = annonce.IsSuccess ? annonce.Value.Publier(temps) : Result.Failure(annonce.Error);
        if (publication.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(publication.Error));
        }

        annonces.Add(annonce.Value);
        return Task.FromResult(Result.Success(annonce.Value.Id.Value));
    }
}
