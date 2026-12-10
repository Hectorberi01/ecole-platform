using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Tests.Application.Fakes;

public sealed class DemandesOtpEnMemoire(UniteDeTravailEnMemoire uniteDeTravail)
    : DepotEnMemoire<DemandeOtp, DemandeOtpId>(uniteDeTravail), IDemandeOtpRepository
{
    public Task<int> CompterDepuisAsync(Telephone telephone, DateTimeOffset depuis, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Count(d => d.Telephone == telephone && d.DemandeeLe >= depuis));

    public Task<DemandeOtp?> DerniereAsync(Telephone telephone, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Where(d => d.Telephone == telephone).MaxBy(d => d.DemandeeLe));
}
