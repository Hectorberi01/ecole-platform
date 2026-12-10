using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

internal sealed class ListerUtilisateursEcoleHandler(ILecteurIdentite lecteur, IUtilisateurCourant courant)
    : IQueryHandler<ListerUtilisateursEcoleQuery, Result<Page<UtilisateurEcoleDto>>>
{
    public async Task<Result<Page<UtilisateurEcoleDto>>> Handle(ListerUtilisateursEcoleQuery request, CancellationToken cancellationToken) =>
        await lecteur.UtilisateursEcoleAsync(courant.RequireEcoleId(), request.Recherche?.Trim(), request.Role, request.Pagination, cancellationToken);
}
