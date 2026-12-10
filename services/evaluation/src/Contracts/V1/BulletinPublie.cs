namespace Evaluation.Contracts.V1;

/// <summary>Topic bulletin : MoyenneCentiemes = moyenne générale × 100 (1325 = 13,25), nulle sans note.</summary>
public sealed record BulletinPublie(Guid BulletinId, Guid EleveId, Guid ClasseId, Guid PeriodeId, int? MoyenneCentiemes, int? Rang, int? Effectif, DateTimeOffset PublieLe);
