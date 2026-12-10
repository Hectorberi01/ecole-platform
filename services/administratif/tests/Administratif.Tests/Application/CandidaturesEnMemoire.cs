using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class CandidaturesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Candidature, CandidatureId>(u), ICandidatureRepository
{
    public Task<IReadOnlyList<Candidature>> DeLaSessionAsync(SessionExamenId session, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.Session == session));
}
