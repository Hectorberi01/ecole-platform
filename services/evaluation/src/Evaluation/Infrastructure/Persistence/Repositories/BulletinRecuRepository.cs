using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class BulletinRecuRepository(EvaluationDbContext db) : IBulletinRecuRepository
{
    public void Add(BulletinRecu bulletin) => db.Set<BulletinRecu>().Add(bulletin);
}
