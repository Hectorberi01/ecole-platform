using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;
using Reporting.Application.Indicateurs;
using Reporting.Domain.Projections;

namespace Reporting.Application.Tableaux.Queries.StatistiquesMinistere;

internal sealed class StatistiquesMinistereHandler(IProjectionStore projections, CalculIndicateurs calcul, IUtilisateurCourant courant)
    : IQueryHandler<StatistiquesMinistereQuery, Result<StatistiquesDto>>
{
    public async Task<Result<StatistiquesDto>> Handle(StatistiquesMinistereQuery request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(courant.RequireEcoleId());
        var indicateurs = await calcul.PourAsync(ecole, cancellationToken);
        var classes = (await projections.ListerAsync<EffectifClasse>(ecole, cancellationToken))
            .Select(c => new ClasseStatistiquesDto(c.Classe, c.Effectif, c.Nouveaux, c.Reinscrits, c.ArrivesParTransfert, c.PartisParTransfert))
            .ToList();
        return new StatistiquesDto(indicateurs.Effectif, indicateurs.TauxReussite, indicateurs.TauxAbsenteisme, classes);
    }
}
