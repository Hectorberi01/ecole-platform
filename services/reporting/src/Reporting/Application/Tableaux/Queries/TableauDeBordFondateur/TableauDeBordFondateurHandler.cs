using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;
using Reporting.Application.Indicateurs;
using Reporting.Application.Tableaux.Queries.ComparerEcoles;
using Reporting.Domain.Indicateurs;

namespace Reporting.Application.Tableaux.Queries.TableauDeBordFondateur;

internal sealed class TableauDeBordFondateurHandler(CalculIndicateurs calcul, IAnnuaireGroupes groupes, IUtilisateurCourant courant)
    : IQueryHandler<TableauDeBordFondateurQuery, Result<GroupeDto>>
{
    public async Task<Result<GroupeDto>> Handle(TableauDeBordFondateurQuery request, CancellationToken cancellationToken)
    {
        var courante = new EcoleId(courant.RequireEcoleId());
        var demandees = request.EcoleIds is { Count: > 0 } ids ? ids.Distinct().Select(i => new EcoleId(i)).ToList() : [courante];
        if (demandees.Any(e => e != courante))
        {
            var groupe = await groupes.EcolesDuGroupeAsync(courante, cancellationToken);
            if (!courant.A(Roles.Fondateur) || demandees.Any(e => !groupe.Contains(e)))
            {
                return ReportingErrors.EcoleHorsGroupe;
            }
        }

        var parEcole = new List<IndicateursEcole>();
        foreach (var ecole in demandees)
        {
            parEcole.Add(await calcul.PourAsync(ecole, cancellationToken));
        }

        var consolide = ConsolidateurGroupe.Consolider(parEcole);
        return new GroupeDto(consolide.Encaisse.Amount, consolide.Attendu.Amount, consolide.TauxRecouvrement, consolide.Impayes.Amount, consolide.Effectif,
            consolide.MasseSalariale.Amount, consolide.ParEcole.Select(IndicateursDto.Depuis).ToList());
    }
}
