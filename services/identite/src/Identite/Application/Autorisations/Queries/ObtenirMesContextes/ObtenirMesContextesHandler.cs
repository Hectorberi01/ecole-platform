using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Autorisations.Queries.ObtenirMesContextes;

internal sealed class ObtenirMesContextesHandler(ILecteurIdentite lecteur, IUtilisateurCourant courant)
    : IQueryHandler<ObtenirMesContextesQuery, Result<IReadOnlyList<ContexteDto>>>
{
    public async Task<Result<IReadOnlyList<ContexteDto>>> Handle(ObtenirMesContextesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.ContextesAsync(courant.RequireId(), cancellationToken));
}
