using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class BulletinRecuRepository(EvaluationDbContext db) : IBulletinRecuRepository
{
    public void Add(BulletinRecu bulletin) => db.Set<BulletinRecu>().Add(bulletin);

    public void Remove(BulletinRecu bulletin) => db.Set<BulletinRecu>().Remove(bulletin);

    public Task<BulletinRecu?> GetAsync(BulletinRecuId id, CancellationToken cancellationToken) =>
        db.Set<BulletinRecu>().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<IReadOnlyList<BulletinRecu>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        await db.Set<BulletinRecu>().Where(b => b.Eleve == eleve).ToListAsync(cancellationToken);
}
