using BuildingBlocks.Domain;

namespace Evaluation.Domain.Bulletins;

public sealed record BulletinValide(BulletinId BulletinId, Guid EleveId, Guid ClasseId, Guid PeriodeId, Guid ValidePar, DateTimeOffset OccurredAt) : IDomainEvent;
