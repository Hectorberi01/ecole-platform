using Communication.Domain.Preferences;

namespace Communication.Application.Abstractions;

public interface IPreferencesRepository
{
    void Add(PreferencesContact preferences);

    Task<PreferencesContact?> DeAsync(Guid utilisateur, CancellationToken cancellationToken);
}
