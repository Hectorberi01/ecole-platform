namespace VieScolaire.Contracts.V1;

/// <summary>Topic cahier-de-textes.</summary>
public sealed record DevoirDonne(Guid EntreeId, Guid DevoirId, Guid ClasseId, string Matiere, DateOnly DateRemise);
