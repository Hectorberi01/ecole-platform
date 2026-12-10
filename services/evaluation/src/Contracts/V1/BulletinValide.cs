namespace Evaluation.Contracts.V1;

/// <summary>Topic bulletin.</summary>
public sealed record BulletinValide(Guid BulletinId, Guid EleveId, Guid ClasseId, Guid PeriodeId, DateTimeOffset ValideLe);
