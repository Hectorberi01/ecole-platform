namespace VieScolaire.Contracts.V1;

/// <summary>Topic seance : RH compte les heures des vacataires (RH-03). Enseignant = UtilisateurId.</summary>
public sealed record SeanceEffectuee(Guid SeanceId, Guid ClasseId, Guid EnseignantId, string Matiere, DateOnly Date, int DureeMinutes);
