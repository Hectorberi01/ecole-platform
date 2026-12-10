using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Tests.Application.Fakes;

public sealed class UtilisateursEnMemoire(UniteDeTravailEnMemoire uniteDeTravail)
    : DepotEnMemoire<Utilisateur, UtilisateurId>(uniteDeTravail), IUtilisateurRepository
{
    public Task<Utilisateur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(u => u.Telephone == telephone).SingleOrDefault());

    public Task<Utilisateur?> ParEmailAsync(Email email, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(u => u.Email == email).SingleOrDefault());

    public Task<IReadOnlyList<Utilisateur>> TuteursDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(u => u.Enfants.Contains(new EnfantSuivi(ecole, eleve))));
}
