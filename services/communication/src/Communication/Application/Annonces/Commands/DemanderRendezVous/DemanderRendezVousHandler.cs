using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Annonces;

namespace Communication.Application.Annonces.Commands.DemanderRendezVous;

internal sealed class DemanderRendezVousHandler(IRendezVousRepository rendezVous, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DemanderRendezVousCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(DemanderRendezVousCommand request, CancellationToken cancellationToken)
    {
        var creneau = CreneauRendezVous.Depuis(request.Debut, request.Duree);
        var demande = creneau.IsSuccess
            ? RendezVous.Demander(new EcoleId(courant.RequireEcoleId()), courant.RequireId(), request.Interlocuteur, request.Eleve, request.Objet, creneau.Value, temps)
            : Result.Failure<RendezVous>(creneau.Error);
        if (demande.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(demande.Error));
        }

        rendezVous.Add(demande.Value);
        return Task.FromResult(Result.Success(demande.Value.Id.Value));
    }
}
