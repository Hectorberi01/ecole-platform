using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Tests.Application.Fakes;

public sealed class BulletinsRecusEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<BulletinRecu, BulletinRecuId>(u), IBulletinRecuRepository
{
    public void Remove(BulletinRecu bulletin) => RetirerOu(b => b.Id == bulletin.Id);

    public Task<IReadOnlyList<BulletinRecu>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult(Ou(b => b.Eleve == eleve));
}
