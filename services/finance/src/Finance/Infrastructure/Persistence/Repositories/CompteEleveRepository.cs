using Finance.Application.Abstractions;
using Finance.Domain.Facturation;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class CompteEleveRepository(FinanceDbContext db) : ICompteEleveRepository
{
    public void Add(CompteEleve compte) => db.Set<CompteEleve>().Add(compte);

    public Task<bool> ExistsForEleveAsync(Guid eleveId, CancellationToken cancellationToken) =>
        db.Set<CompteEleve>().AnyAsync(c => c.EleveId == eleveId, cancellationToken);

    public Task<CompteEleve?> GetByEleveAsync(Guid eleveId, CancellationToken cancellationToken) =>
        db.Set<CompteEleve>().AsNoTracking().SingleOrDefaultAsync(c => c.EleveId == eleveId, cancellationToken);
}
