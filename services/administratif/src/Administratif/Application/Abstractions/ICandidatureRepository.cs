using Administratif.Domain.Examens;

namespace Administratif.Application.Abstractions;

public interface ICandidatureRepository
{
    void Add(Candidature candidature);

    Task<Candidature?> GetAsync(CandidatureId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Candidature>> DeLaSessionAsync(SessionExamenId session, CancellationToken cancellationToken);
}
