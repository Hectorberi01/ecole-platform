namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Double réservation détectée : Enseignant ou Salle, avec la classe qui occupe déjà le créneau.</summary>
public sealed record Conflit(CreneauId Creneau, string Ressource, Guid ClasseEnConflit);
