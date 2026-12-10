using Communication.Application.Abstractions;
using Communication.Domain.Preferences;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class PreferencesRepository(CommunicationDbContext db) : IPreferencesRepository
{
    public void Add(PreferencesContact preferences) => db.Set<PreferencesContact>().Add(preferences);

    public Task<PreferencesContact?> DeAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        db.Set<PreferencesContact>().SingleOrDefaultAsync(p => p.Utilisateur == utilisateur, cancellationToken);
}
