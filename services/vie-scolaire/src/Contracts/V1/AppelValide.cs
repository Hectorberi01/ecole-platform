namespace VieScolaire.Contracts.V1;

/// <summary>Topic seance : décompte de l'appel.</summary>
public sealed record AppelValide(Guid SeanceId, Guid ClasseId, DateOnly Date, int Presents, int Absents, int Retards);
