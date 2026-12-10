using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Abstractions;

public interface IAnneeScolaireRepository
{
    void Add(AnneeScolaire annee);

    Task<AnneeScolaire?> GetAsync(AnneeScolaireId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<AnneeScolaire>> DeLEcoleAsync(CancellationToken cancellationToken);
}
