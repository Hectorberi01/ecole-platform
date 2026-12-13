using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.Discipline.Queries.ListerIncidents;

internal sealed class ListerIncidentsHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerIncidentsQuery, Result<IReadOnlyList<IncidentDto>>>
{
    public async Task<Result<IReadOnlyList<IncidentDto>>> Handle(ListerIncidentsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.IncidentsAsync(cancellationToken));
}
