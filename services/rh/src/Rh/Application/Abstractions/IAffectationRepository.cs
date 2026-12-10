using Rh.Domain.Affectations;

namespace Rh.Application.Abstractions;

public interface IAffectationRepository
{
    void Add(Affectation affectation);

    Task<Affectation?> GetAsync(AffectationId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Affectation>> DeLaClasseAsync(Guid classe, CancellationToken cancellationToken);
}
