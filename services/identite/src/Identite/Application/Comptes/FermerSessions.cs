using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes;

internal static class FermerSessions
{
    public static async Task ToutesAsync(ISessionRepository sessions, UtilisateurId utilisateur, TimeProvider temps, CancellationToken cancellationToken)
    {
        foreach (var session in await sessions.ActivesDeLUtilisateurAsync(utilisateur, cancellationToken))
        {
            session.Revoquer(temps);
        }
    }
}
