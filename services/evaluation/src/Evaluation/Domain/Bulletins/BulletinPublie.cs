using BuildingBlocks.Domain;
using Evaluation.Domain.Calcul;

namespace Evaluation.Domain.Bulletins;

public sealed record BulletinPublie(BulletinId BulletinId, Guid EleveId, Guid ClasseId, Guid PeriodeId, Moyenne? MoyenneGenerale, Rang? Rang, DateTimeOffset OccurredAt) : IDomainEvent;
