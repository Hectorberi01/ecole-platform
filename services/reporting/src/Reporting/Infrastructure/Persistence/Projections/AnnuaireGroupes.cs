using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Reporting.Application.Abstractions;

namespace Reporting.Infrastructure.Persistence.Projections;

internal sealed class AnnuaireGroupes(ReportingDbContext db) : IAnnuaireGroupes
{
    public async Task<IReadOnlyList<EcoleId>> EcolesDuGroupeAsync(EcoleId ecole, CancellationToken cancellationToken)
    {
        var groupe = await db.Set<EcoleDuGroupe>().Where(e => e.Ecole == ecole.Value).Select(e => e.Groupe).SingleOrDefaultAsync(cancellationToken);
        if (groupe is null)
        {
            return [ecole];
        }

        var ecoles = await db.Set<EcoleDuGroupe>().Where(e => e.Groupe == groupe).Select(e => e.Ecole).ToListAsync(cancellationToken);
        return ecoles.Select(e => new EcoleId(e)).ToList();
    }
}
