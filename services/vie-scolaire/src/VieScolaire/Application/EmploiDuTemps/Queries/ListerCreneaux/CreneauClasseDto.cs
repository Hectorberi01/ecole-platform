namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;

/// <summary>Enseignant : compte de l'enseignant ; Publie : emploi du temps publié.</summary>
public sealed record CreneauClasseDto(Guid ClasseId, string Jour, TimeOnly Debut, TimeOnly Fin, string Matiere, Guid Enseignant, string? Salle, bool Publie);
