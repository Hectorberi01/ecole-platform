using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Encaissement.Queries.VerifierRecu;

internal sealed class VerifierRecuHandler(ILecteurFinance lecteur) : IQueryHandler<VerifierRecuQuery, Result<RecuVerifieDto>>
{
    public async Task<Result<RecuVerifieDto>> Handle(VerifierRecuQuery request, CancellationToken cancellationToken) =>
        await lecteur.RecuAsync(request.Jeton.Trim(), cancellationToken) is { } recu ? recu : FinanceErrors.RecuIntrouvable;
}
