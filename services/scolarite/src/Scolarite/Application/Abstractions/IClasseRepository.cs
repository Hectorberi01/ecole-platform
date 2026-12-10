using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Abstractions;

public interface IClasseRepository
{
    void Add(Classe classe);

    Task<Classe?> GetAsync(ClasseId id, CancellationToken cancellationToken);
}
