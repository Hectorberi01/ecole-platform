using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Familles;

namespace Scolarite.Tests.Application.Fakes;

public sealed class TuteursEnMemoire(UniteDeTravailEnMemoire u, IUtilisateurCourant courant) : DepotEnMemoire<Tuteur, TuteurId>(u), ITuteurRepository
{
    public Task<Tuteur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(t => t.TenantId == courant.EcoleId && t.Telephone == telephone).SingleOrDefault());

    public Task<IReadOnlyList<Tuteur>> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(t => t.TenantId == courant.EcoleId && t.Utilisateur == utilisateur));
}
