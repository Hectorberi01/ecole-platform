using Plateforme.Domain.Abonnements;

namespace Plateforme.Application.Abstractions;

public interface IOffreRepository
{
    void Add(Offre offre);

    Task<Offre?> GetAsync(OffreId id, CancellationToken cancellationToken);

    Task<Offre?> ParNomAsync(string nom, CancellationToken cancellationToken);
}
