namespace Identite.Application.Sessions.Commands.ConnexionDev;

public sealed record SessionDto(string UtilisateurId, string Nom, IReadOnlyList<AffiliationDto> Affiliations);
