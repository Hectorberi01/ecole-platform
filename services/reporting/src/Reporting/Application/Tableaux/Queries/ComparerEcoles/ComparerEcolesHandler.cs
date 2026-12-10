using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;
using Reporting.Application.Indicateurs;
using Reporting.Domain.Indicateurs;

namespace Reporting.Application.Tableaux.Queries.ComparerEcoles;

internal sealed class ComparerEcolesHandler(CalculIndicateurs calcul, IAnnuaireGroupes groupes, IUtilisateurCourant courant)
    : IQueryHandler<ComparerEcolesQuery, Result<GroupeDto>>
{
    public async Task<Result<GroupeDto>> Handle(ComparerEcolesQuery request, CancellationToken cancellationToken)
    {
        var parEcole = new List<IndicateursEcole>();
        foreach (var ecole in await groupes.EcolesDuGroupeAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken))
        {
            parEcole.Add(await calcul.PourAsync(ecole, cancellationToken));
        }

        var groupe = ConsolidateurGroupe.Consolider(parEcole);
        return new GroupeDto(groupe.Encaisse.Amount, groupe.Attendu.Amount, groupe.TauxRecouvrement, groupe.Impayes.Amount, groupe.Effectif,
            groupe.MasseSalariale.Amount, groupe.ParEcole.Select(IndicateursDto.Depuis).ToList());
    }
}
