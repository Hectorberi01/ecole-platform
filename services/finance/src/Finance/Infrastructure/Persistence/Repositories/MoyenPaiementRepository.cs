using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class MoyenPaiementRepository(FinanceDbContext db) : IMoyenPaiementRepository
{
    public void Add(MoyenPaiement moyen) => db.Set<MoyenPaiement>().Add(moyen);

    public async Task<IReadOnlyList<MoyenPaiement>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        await db.Set<MoyenPaiement>().ToListAsync(cancellationToken);
}
