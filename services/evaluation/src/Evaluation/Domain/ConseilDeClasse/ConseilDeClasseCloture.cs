using BuildingBlocks.Domain;

namespace Evaluation.Domain.ConseilDeClasse;

public sealed record ConseilDeClasseCloture(ConseilDeClasseId ConseilDeClasseId, Guid ClasseId, Guid PeriodeId, int NombreDecisions, DateTimeOffset OccurredAt) : IDomainEvent;
