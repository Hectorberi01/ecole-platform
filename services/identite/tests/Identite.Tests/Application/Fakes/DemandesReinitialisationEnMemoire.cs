using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Tests.Application.Fakes;

public sealed class DemandesReinitialisationEnMemoire(UniteDeTravailEnMemoire uniteDeTravail)
    : DepotEnMemoire<DemandeReinitialisation, DemandeReinitialisationId>(uniteDeTravail), IDemandeReinitialisationRepository
{
    public Task<int> CompterDepuisAsync(UtilisateurId utilisateur, DateTimeOffset depuis, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Count(d => d.Utilisateur == utilisateur && d.DemandeeLe >= depuis));
}
