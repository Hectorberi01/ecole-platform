namespace VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;

public sealed record CreneauDto(string Jour, TimeOnly Debut, TimeOnly Fin, string Matiere, Guid Enseignant, string? Salle);
