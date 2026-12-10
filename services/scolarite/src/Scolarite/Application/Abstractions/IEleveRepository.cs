using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Abstractions;

public interface IEleveRepository
{
    void Add(Eleve eleve);

    Task<Eleve?> GetAsync(EleveId id, CancellationToken cancellationToken);

    /// <summary>Élèves de l'école dont ce tuteur est responsable.</summary>
    Task<IReadOnlyList<Eleve>> DuTuteurAsync(TuteurId tuteur, CancellationToken cancellationToken);
}
