using Administratif.Domain.Cartes;

namespace Administratif.Application.Abstractions;

public interface ICarteRepository
{
    void Add(CarteEleve carte);

    Task<CarteEleve?> DeLEleveAsync(Guid eleve, Guid anneeScolaire, CancellationToken cancellationToken);
}
