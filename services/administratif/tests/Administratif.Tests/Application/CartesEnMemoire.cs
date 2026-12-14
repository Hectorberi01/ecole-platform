using Administratif.Application.Abstractions;
using Administratif.Domain.Cartes;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class CartesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<CarteEleve, CarteEleveId>(u), ICarteRepository
{
    public Task<CarteEleve?> DeLEleveAsync(Guid eleve, Guid anneeScolaire, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.Eleve == eleve && c.AnneeScolaire == anneeScolaire).SingleOrDefault());

    public Task<IReadOnlyList<CarteEleve>> DeLAnneeAsync(Guid anneeScolaire, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.AnneeScolaire == anneeScolaire));
}
