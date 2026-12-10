namespace Identite.Contracts.V1;

/// <summary>Topic utilisateur.</summary>
public sealed record RoleRetire(Guid UtilisateurId, Guid AttributionId, string Role, Guid? EcoleId, DateTimeOffset RetireLe);
