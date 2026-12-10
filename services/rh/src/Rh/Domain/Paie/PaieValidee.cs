using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

public sealed record PaieValidee(PeriodeDePaieId PeriodeDePaieId, MoisPaie Mois, Money MasseSalariale, int NombreBulletins, DateTimeOffset OccurredAt) : IDomainEvent;
