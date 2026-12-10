using Finance.Application.Abstractions;
using Finance.Domain.Depenses;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class DepenseRepository(FinanceDbContext db) : IDepenseRepository
{
    public void Add(Depense depense) => db.Set<Depense>().Add(depense);
}
