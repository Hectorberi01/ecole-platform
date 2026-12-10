namespace Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;

public sealed record TuteurDto(Guid Id, string Nom, string Prenoms, string Telephone, string Lien, bool ContactPrincipal);
