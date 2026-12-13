using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Caisse.Queries.SessionCourante;

internal sealed class SessionCouranteHandler(ILecteurFinance lecteur, IUtilisateurCourant courant) : IQueryHandler<SessionCouranteQuery, Result<SessionCaisseDto>>
{
    public async Task<Result<SessionCaisseDto>> Handle(SessionCouranteQuery request, CancellationToken cancellationToken) =>
        await lecteur.SessionOuverteAsync(courant.RequireId(), cancellationToken) is { } session ? session : FinanceErrors.SessionIntrouvable;
}
