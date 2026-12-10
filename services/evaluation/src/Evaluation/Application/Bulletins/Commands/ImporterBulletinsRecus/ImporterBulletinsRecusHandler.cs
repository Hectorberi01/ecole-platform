using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Bulletins.Commands.ImporterBulletinsRecus;

internal sealed class ImporterBulletinsRecusHandler(IReferentielLocal referentiel, IBulletinRepository bulletins, IBulletinRecuRepository recus, TimeProvider temps)
    : ICommandHandler<ImporterBulletinsRecusCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ImporterBulletinsRecusCommand request, CancellationToken cancellationToken)
    {
        if (await referentiel.OrigineDuTransfertAsync(request.DemandeTransfertId, cancellationToken) is not { } origine)
        {
            return 0;
        }

        var ecoleOrigine = EcoleOrigine.Depuis(origine.Ecole, "École d'origine");
        if (ecoleOrigine.IsFailure)
        {
            return ecoleOrigine.Error;
        }

        var publies = await bulletins.PubliesDeAsync(new EcoleId(origine.Ecole), origine.Eleve, cancellationToken);
        foreach (var bulletin in publies)
        {
            var lignes = bulletin.Lignes.Where(l => l.Moyenne is not null).Select(l => (l.Matiere.Valeur, (int?)l.Coefficient.Valeur, l.Moyenne!.Valeur)).ToList();
            var recu = BulletinRecu.Enregistrer(
                new EcoleId(request.EcoleAccueilId), request.EleveAccueilId, ecoleOrigine.Value, bulletin.Periode.ToString(), lignes,
                bulletin.MoyenneGenerale?.Valeur, bulletin.Pdf, prisEnCompte: true, temps);
            if (recu.IsFailure)
            {
                return recu.Error;
            }

            recus.Add(recu.Value);
        }

        return publies.Count;
    }
}
