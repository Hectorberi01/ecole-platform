namespace Communication.Contracts.V1;

/// <summary>Topic preferences.</summary>
public sealed record PreferencesModifiees(Guid PreferencesId, Guid UtilisateurId, DateTimeOffset ModifieesLe);
