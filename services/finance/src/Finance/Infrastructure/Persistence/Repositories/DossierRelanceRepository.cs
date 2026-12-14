using Finance.Application.Abstractions;
using Finance.Domain.Recouvrement;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class DossierRelanceRepository(FinanceDbContext db) : IDossierRelanceRepository
{
    public void Add(DossierRelance dossier) => db.Set<DossierRelance>().Add(dossier);

    public Task<DossierRelance?> GetAsync(DossierRelanceId id, CancellationToken cancellationToken) =>
        db.Set<DossierRelance>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<IReadOnlyList<DossierRelance>> OuvertsAsync(CancellationToken cancellationToken) =>
        await db.Set<DossierRelance>().Where(d => d.ClosLe == null).ToListAsync(cancellationToken);
}
