using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class PeriodeDePaieRepository(RhDbContext db) : IPeriodeDePaieRepository
{
    public void Add(PeriodeDePaie periode) => db.Set<PeriodeDePaie>().Add(periode);

    public Task<PeriodeDePaie?> PourAsync(MoisPaie mois, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mois);
        return db.Set<PeriodeDePaie>().SingleOrDefaultAsync(p => p.Mois.Annee == mois.Annee && p.Mois.Mois == mois.Mois, cancellationToken);
    }
}
