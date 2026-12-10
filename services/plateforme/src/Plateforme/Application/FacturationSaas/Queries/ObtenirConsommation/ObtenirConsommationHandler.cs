using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;

internal sealed class ObtenirConsommationHandler(ILecteurPlateforme lecteur, IUtilisateurCourant courant, TimeProvider temps)
    : IQueryHandler<ObtenirConsommationQuery, Result<ConsommationDto>>
{
    public async Task<Result<ConsommationDto>> Handle(ObtenirConsommationQuery request, CancellationToken cancellationToken) =>
        await lecteur.ConsommationAsync(courant.RequireEcoleId(), DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime), cancellationToken);
}
