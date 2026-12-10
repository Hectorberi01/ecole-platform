namespace Identite.Contracts.V1;

/// <summary>Topic session : déconnexion forcée de l'appareil.</summary>
public sealed record SessionRevoquee(Guid SessionId, Guid UtilisateurId, DateTimeOffset RevoqueeLe);
