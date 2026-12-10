using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

public sealed record PaiePayee(PeriodeDePaieId PeriodeDePaieId, MoisPaie Mois, DateTimeOffset OccurredAt) : IDomainEvent;
