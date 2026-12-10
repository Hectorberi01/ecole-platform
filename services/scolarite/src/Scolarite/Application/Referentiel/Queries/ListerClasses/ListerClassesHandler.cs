using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Referentiel.Queries.ListerClasses;

internal sealed class ListerClassesHandler(ILecteurScolarite lecteur) : IQueryHandler<ListerClassesQuery, Result<IReadOnlyList<ClasseDto>>>
{
    public async Task<Result<IReadOnlyList<ClasseDto>>> Handle(ListerClassesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.ClassesAsync(request.AnneeScolaireId, cancellationToken));
}
