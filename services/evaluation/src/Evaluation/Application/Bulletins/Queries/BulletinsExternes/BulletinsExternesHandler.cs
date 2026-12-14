using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Bulletins.Queries.BulletinsExternes;

internal sealed class BulletinsExternesHandler(IBulletinRecuRepository recus) : IQueryHandler<BulletinsExternesQuery, Result<IReadOnlyList<BulletinExterneDto>>>
{
    public async Task<Result<IReadOnlyList<BulletinExterneDto>>> Handle(BulletinsExternesQuery request, CancellationToken cancellationToken)
    {
        var bulletins = await recus.DeLEleveAsync(request.EleveId, cancellationToken);
        return bulletins
            .OrderByDescending(b => b.Annee)
            .ThenByDescending(b => b.EnregistreLe)
            .Select(b => new BulletinExterneDto(
                b.Id.Value, b.Eleve, b.Origine.Nom, b.Annee, b.Periode, b.Classe, b.MoyenneGenerale, b.Rang, b.Effectif, b.Appreciation,
                b.Saisi ? "saisie" : "transfert", b.Scan is not null, b.EnregistreLe))
            .ToList();
    }
}
