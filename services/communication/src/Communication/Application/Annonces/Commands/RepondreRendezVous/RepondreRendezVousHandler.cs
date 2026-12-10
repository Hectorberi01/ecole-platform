using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Annonces;

namespace Communication.Application.Annonces.Commands.RepondreRendezVous;

internal sealed class RepondreRendezVousHandler(IRendezVousRepository rendezVous, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<RepondreRendezVousCommand, Result>
{
    public async Task<Result> Handle(RepondreRendezVousCommand request, CancellationToken cancellationToken)
    {
        var existant = await rendezVous.GetAsync(new RendezVousId(request.RendezVousId), cancellationToken);
        if (existant is null || existant.Interlocuteur != courant.RequireId())
        {
            return Result.Failure(CommunicationErrors.RendezVousIntrouvable);
        }

        return request.Accepte ? existant.Confirmer(temps) : existant.Refuser(request.Motif ?? string.Empty);
    }
}
