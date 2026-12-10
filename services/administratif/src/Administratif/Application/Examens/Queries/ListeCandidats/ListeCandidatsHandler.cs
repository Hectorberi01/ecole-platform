using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Queries.ListeCandidats;

/// <summary>Petite liste par session : lue sur les agrégats.</summary>
internal sealed class ListeCandidatsHandler(ICandidatureRepository candidatures) : IQueryHandler<ListeCandidatsQuery, Result<IReadOnlyList<CandidatDto>>>
{
    public async Task<Result<IReadOnlyList<CandidatDto>>> Handle(ListeCandidatsQuery request, CancellationToken cancellationToken)
    {
        var inscrites = await candidatures.DeLaSessionAsync(new SessionExamenId(request.SessionId), cancellationToken);
        return Result.Success<IReadOnlyList<CandidatDto>>(inscrites
            .Select(c => new CandidatDto(c.Id.Value, c.Eleve, c.Serie, c.Statut.ToString(), c.Resultat?.Admis, c.Resultat?.Mention?.ToString()))
            .ToList());
    }
}
