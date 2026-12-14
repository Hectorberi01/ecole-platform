using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Abstractions;

/// <summary>Bulletins d'autres écoles : reçus avec un transfert ou saisis d'après le papier.</summary>
public interface IBulletinRecuRepository
{
    void Add(BulletinRecu bulletin);

    void Remove(BulletinRecu bulletin);

    Task<BulletinRecu?> GetAsync(BulletinRecuId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BulletinRecu>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken);
}
