namespace Scolarite.Contracts.V1;

/// <summary>Topic eleve.</summary>
public sealed record TuteurDetache(Guid EleveId, Guid TuteurId, DateTimeOffset DetacheLe);
