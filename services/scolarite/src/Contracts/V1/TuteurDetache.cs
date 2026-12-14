namespace Scolarite.Contracts.V1;

/// <summary>Topic eleve. CompteId : compte parent du tuteur, que Identite détache de l'élève (nul si le tuteur n'a pas de compte).</summary>
public sealed record TuteurDetache(Guid EleveId, Guid TuteurId, DateTimeOffset DetacheLe, Guid? CompteId = null);
