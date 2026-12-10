namespace Identite.Application.Sessions.Commands.ConnexionDev;

public sealed record AffiliationDto(Guid TenantId, string Ecole, string Slug, IReadOnlyList<string> Roles);
