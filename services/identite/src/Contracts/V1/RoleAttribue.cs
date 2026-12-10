namespace Identite.Contracts.V1;

/// <summary>Topic utilisateur : EcoleId nul pour l'administrateur plateforme, ClasseId pour un rôle limité à une classe.</summary>
public sealed record RoleAttribue(Guid UtilisateurId, Guid AttributionId, string Role, Guid? EcoleId, Guid? ClasseId, DateTimeOffset AttribueLe);
