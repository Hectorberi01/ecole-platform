using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.Discipline.Queries.ListerSanctions;

internal sealed class ListerSanctionsHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerSanctionsQuery, Result<IReadOnlyList<SanctionDto>>>
{
    public async Task<Result<IReadOnlyList<SanctionDto>>> Handle(ListerSanctionsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.SanctionsAsync(cancellationToken));
}
