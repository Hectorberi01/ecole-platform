using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Tests.Application.Fakes;

public sealed class AbonnementsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Abonnement, AbonnementId>(u), IAbonnementRepository
{
    public Task<Abonnement?> EnCoursAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(a => a.Ecole == ecole && a.Statut != StatutAbonnement.Resilie).SingleOrDefault());

    public Task<IReadOnlyList<Abonnement>> AFacturerAsync(DateOnly date, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(a => a.AFacturer(date)));
}
