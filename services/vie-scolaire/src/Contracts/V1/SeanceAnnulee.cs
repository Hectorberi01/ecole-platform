namespace VieScolaire.Contracts.V1;

/// <summary>Topic seance.</summary>
public sealed record SeanceAnnulee(Guid SeanceId, Guid ClasseId, DateOnly Date);
