using BuildingBlocks.Domain;

namespace Evaluation.Domain.BulletinsExternes;

public sealed record BulletinRecuEnregistre(BulletinRecuId BulletinRecuId, Guid EleveId, bool PrisEnCompte, DateTimeOffset OccurredAt) : IDomainEvent;
