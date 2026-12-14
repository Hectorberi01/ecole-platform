using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Comptes.Queries.ListerInterlocuteurs;

internal sealed class ListerInterlocuteursHandler(ILecteurIdentite lecteur, IUtilisateurCourant courant)
    : IQueryHandler<ListerInterlocuteursQuery, Result<IReadOnlyList<InterlocuteurDto>>>
{
    public async Task<Result<IReadOnlyList<InterlocuteurDto>>> Handle(ListerInterlocuteursQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.InterlocuteursAsync(courant.RequireEcoleId(), cancellationToken));
}
