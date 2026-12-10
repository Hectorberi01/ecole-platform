using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Application.Fakes;

public sealed class AnneesEnMemoire(UniteDeTravailEnMemoire u, IUtilisateurCourant courant)
    : DepotEnMemoire<AnneeScolaire, AnneeScolaireId>(u), IAnneeScolaireRepository
{
    public Task<IReadOnlyList<AnneeScolaire>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Ou(a => a.TenantId == courant.EcoleId));
}
