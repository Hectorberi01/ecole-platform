namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;

/// <summary>EnseignantId : compte de l'enseignant ; AppelValide : appel figé (absences créées).</summary>
public sealed record SeanceDto(Guid Id, Guid ClasseId, DateOnly Date, TimeOnly Debut, TimeOnly Fin, string Matiere, Guid EnseignantId, string Statut, bool AppelValide);
