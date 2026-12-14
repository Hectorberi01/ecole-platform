using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Annonces.Queries.ListerRendezVous;

internal sealed class ListerRendezVousHandler(ILecteurCommunication lecteur, IUtilisateurCourant courant) : IQueryHandler<ListerRendezVousQuery, Result<IReadOnlyList<RendezVousDto>>>
{
    public async Task<Result<IReadOnlyList<RendezVousDto>>> Handle(ListerRendezVousQuery request, CancellationToken cancellationToken)
    {
        var demandeur = courant.AUnDe(Roles.Personnel) ? (Guid?)null : courant.RequireId();
        return Result.Success(await lecteur.RendezVousAsync(demandeur, cancellationToken));
    }
}
