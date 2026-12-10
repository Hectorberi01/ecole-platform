using VieScolaire.Domain.Discipline;

namespace VieScolaire.Application.Abstractions;

public interface ISanctionRepository
{
    void Add(Sanction sanction);

    Task<Sanction?> GetAsync(SanctionId id, CancellationToken cancellationToken);
}
