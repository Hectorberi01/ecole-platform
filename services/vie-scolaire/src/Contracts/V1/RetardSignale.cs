namespace VieScolaire.Contracts.V1;

/// <summary>Topic seance.</summary>
public sealed record RetardSignale(Guid SeanceId, Guid EleveId, Guid ClasseId, int Minutes, DateOnly? Date = null);
