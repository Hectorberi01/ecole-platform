using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Tests.Application.Fakes;

public sealed class SessionsEnMemoire(UniteDeTravailEnMemoire uniteDeTravail) : DepotEnMemoire<Session, SessionId>(uniteDeTravail), ISessionRepository
{
    public Task<IReadOnlyList<Session>> ActivesDeLUtilisateurAsync(UtilisateurId utilisateur, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Session>>(Ou(s => s.Utilisateur == utilisateur && s.Statut == StatutSession.Active).ToList());
}
