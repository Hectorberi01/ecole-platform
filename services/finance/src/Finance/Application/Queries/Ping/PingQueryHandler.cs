using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace Finance.Application.Queries.Ping;

internal sealed class PingQueryHandler(IUtilisateurCourant utilisateur) : IQueryHandler<PingQuery, PingResponse>
{
    public Task<PingResponse> Handle(PingQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new PingResponse(FinanceModule.Name, utilisateur.EcoleId));
}
