using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Recouvrement;

namespace Finance.Application.Recouvrement.Commands.SuivreRelances;

internal sealed class SuivreRelancesHandler(IEcheancierRepository echeanciers, IDossierRelanceRepository dossiers, TimeProvider temps)
    : ICommandHandler<SuivreRelancesCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SuivreRelancesCommand request, CancellationToken cancellationToken)
    {
        var enRetard = (await echeanciers.AvecRetardsAsync(cancellationToken)).ToDictionary(e => e.Id);
        var ouverts = await dossiers.OuvertsAsync(cancellationToken);
        var touches = 0;
        foreach (var dossier in ouverts)
        {
            var echeancier = enRetard.GetValueOrDefault(dossier.Echeancier);
            var reste = echeancier?.ResteEnRetard ?? Money.Zero();
            if (dossier.Suivre(reste, echeancier?.EnRetardDepuis ?? dossier.EnRetardDepuis, DelaisRelance.Defaut, temps))
            {
                touches++;
            }
        }

        var suivis = ouverts.Select(d => d.Echeancier).ToHashSet();
        foreach (var echeancier in enRetard.Values.Where(e => !suivis.Contains(e.Id) && e.ResteEnRetard.Amount > 0))
        {
            dossiers.Add(DossierRelance.Ouvrir(new EcoleId(echeancier.TenantId), echeancier.Id, echeancier.Eleve, echeancier.EnRetardDepuis!.Value, temps));
            touches++;
        }

        return touches;
    }
}
