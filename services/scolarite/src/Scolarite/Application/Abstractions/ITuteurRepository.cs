using Scolarite.Domain.Familles;

namespace Scolarite.Application.Abstractions;

public interface ITuteurRepository
{
    void Add(Tuteur tuteur);

    Task<Tuteur?> GetAsync(TuteurId id, CancellationToken cancellationToken);

    Task<Tuteur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken);

    /// <summary>Tuteurs liés à ce compte parent dans l'école courante.</summary>
    Task<IReadOnlyList<Tuteur>> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken);
}
