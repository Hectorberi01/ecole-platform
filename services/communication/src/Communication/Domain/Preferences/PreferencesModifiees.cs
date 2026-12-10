using BuildingBlocks.Domain;

namespace Communication.Domain.Preferences;

public sealed record PreferencesModifiees(PreferencesContactId PreferencesContactId, Guid Utilisateur, DateTimeOffset OccurredAt) : IDomainEvent;
