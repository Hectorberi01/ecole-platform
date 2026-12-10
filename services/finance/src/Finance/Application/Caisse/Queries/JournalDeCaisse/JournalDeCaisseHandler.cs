using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Caisse.Queries.JournalDeCaisse;

internal sealed class JournalDeCaisseHandler(ILecteurFinance lecteur) : IQueryHandler<JournalDeCaisseQuery, Result<JournalCaisseDto>>
{
    public async Task<Result<JournalCaisseDto>> Handle(JournalDeCaisseQuery request, CancellationToken cancellationToken) =>
        await lecteur.JournalDeCaisseAsync(request.SessionId, cancellationToken) is { } journal ? journal : FinanceErrors.SessionIntrouvable;
}
