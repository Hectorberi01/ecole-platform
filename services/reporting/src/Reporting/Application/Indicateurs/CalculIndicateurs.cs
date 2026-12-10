using BuildingBlocks.Domain;
using Reporting.Application.Abstractions;
using Reporting.Domain.Indicateurs;
using Reporting.Domain.Projections;

namespace Reporting.Application.Indicateurs;

/// <summary>Indicateurs d'une école calculés sur ses projections.</summary>
internal sealed class CalculIndicateurs(IProjectionStore projections)
{
    public async Task<IndicateursEcole> PourAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        CalculateurIndicateurs.Calculer(
            ecole,
            await projections.ListerAsync<EncaissementsParJour>(ecole, cancellationToken),
            await projections.ListerAsync<SituationFinanciereEleve>(ecole, cancellationToken),
            await projections.ListerAsync<EffectifClasse>(ecole, cancellationToken),
            await projections.ListerAsync<MasseSalarialeMois>(ecole, cancellationToken),
            await projections.ListerAsync<PresencesClasseMois>(ecole, cancellationToken),
            await projections.ListerAsync<ResultatsClassePeriode>(ecole, cancellationToken));
}
