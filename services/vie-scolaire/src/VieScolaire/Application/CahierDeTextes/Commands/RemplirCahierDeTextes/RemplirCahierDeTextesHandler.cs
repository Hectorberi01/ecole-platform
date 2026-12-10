using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.CahierDeTextes;

namespace VieScolaire.Application.CahierDeTextes.Commands.RemplirCahierDeTextes;

internal sealed class RemplirCahierDeTextesHandler(ICahierDeTextesRepository cahier, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<RemplirCahierDeTextesCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(RemplirCahierDeTextesCommand request, CancellationToken cancellationToken)
    {
        var auteur = courant.RequireId();
        var entree = EntreeCahierDeTextes.Remplir(new EcoleId(courant.RequireEcoleId()), request.ClasseId, request.Matiere, request.Date, request.SeanceId, auteur, request.Contenu);
        var devoir = entree.IsSuccess && request.Devoir is { } d
            ? entree.Value.DonnerDevoir(auteur, d.Consigne, d.Remise, temps)
            : Result.Success<DevoirId>(default);
        if (entree.IsFailure || devoir.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(entree.IsFailure ? entree.Error : devoir.Error));
        }

        cahier.Add(entree.Value);
        return Task.FromResult(Result.Success(entree.Value.Id.Value));
    }
}
