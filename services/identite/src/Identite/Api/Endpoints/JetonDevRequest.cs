namespace Identite.Api.Endpoints;

public sealed record JetonDevRequest(string UtilisateurId, string Nom, Guid TenantId, string Role, IReadOnlyList<Guid>? Eleves = null);
