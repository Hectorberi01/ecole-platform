using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Preferences;

namespace Communication.Tests.Application.Fakes;

public sealed class PreferencesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<PreferencesContact, PreferencesContactId>(u), IPreferencesRepository
{
    public Task<PreferencesContact?> DeAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(p => p.Utilisateur == utilisateur).SingleOrDefault());
}
