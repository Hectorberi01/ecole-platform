using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace Administratif.Application.Queries.Ping;

internal sealed class PingQueryHandler(IUtilisateurCourant utilisateur) : IQueryHandler<PingQuery, PingResponse>
{
    public Task<PingResponse> Handle(PingQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new PingResponse(AdministratifModule.Name, utilisateur.EcoleId));
}
