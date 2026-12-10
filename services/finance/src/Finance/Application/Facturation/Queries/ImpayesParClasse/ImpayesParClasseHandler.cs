using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Facturation.Queries.ImpayesParClasse;

internal sealed class ImpayesParClasseHandler(ILecteurFinance lecteur, TimeProvider temps) : IQueryHandler<ImpayesParClasseQuery, Result<IReadOnlyList<ImpayeDto>>>
{
    public async Task<Result<IReadOnlyList<ImpayeDto>>> Handle(ImpayesParClasseQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.ImpayesAsync(request.ClasseId, DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime), cancellationToken));
}
