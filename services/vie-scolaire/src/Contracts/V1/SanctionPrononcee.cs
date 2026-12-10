namespace VieScolaire.Contracts.V1;

/// <summary>Topic sanction : Type = Avertissement, Retenue, TravailDInteretGeneral, ExclusionTemporaire ou ExclusionDefinitive. Jamais transmis à une autre école.</summary>
public sealed record SanctionPrononcee(Guid SanctionId, Guid EleveId, string Type, DateOnly Debut);
