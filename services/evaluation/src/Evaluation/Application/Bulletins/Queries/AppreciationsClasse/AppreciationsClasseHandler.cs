using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Bulletins.Queries.AppreciationsClasse;

internal sealed class AppreciationsClasseHandler(IBulletinRepository bulletins) : IQueryHandler<AppreciationsClasseQuery, Result<IReadOnlyList<AppreciationsEleveDto>>>
{
    public async Task<Result<IReadOnlyList<AppreciationsEleveDto>>> Handle(AppreciationsClasseQuery request, CancellationToken cancellationToken)
    {
        var liste = await bulletins.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken);
        IReadOnlyList<AppreciationsEleveDto> appreciations = liste
            .Select(b => new AppreciationsEleveDto(
                b.Eleve,
                b.AppreciationGenerale?.Texte,
                b.Lignes.Where(l => l.Appreciation is not null).ToDictionary(l => l.Matiere.Valeur, l => l.Appreciation!.Texte, StringComparer.Ordinal)))
            .ToList();
        return Result.Success(appreciations);
    }
}
