namespace Communication.Application.Messagerie.Queries.RechercherParents;

public sealed record ParentDestinataireDto(Guid UtilisateurId, string Nom, Guid EleveId, string Eleve);
