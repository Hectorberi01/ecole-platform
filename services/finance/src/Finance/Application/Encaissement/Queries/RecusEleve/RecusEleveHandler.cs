using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Application.Encaissement.Queries.ListerRecus;

namespace Finance.Application.Encaissement.Queries.RecusEleve;

internal sealed class RecusEleveHandler(ILecteurFinance lecteur) : IQueryHandler<RecusEleveQuery, Result<IReadOnlyList<RecuDto>>>
{
    public async Task<Result<IReadOnlyList<RecuDto>>> Handle(RecusEleveQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.RecusAsync(null, request.EleveId, cancellationToken));
}
