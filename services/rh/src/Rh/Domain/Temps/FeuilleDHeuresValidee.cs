using BuildingBlocks.Domain;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;

namespace Rh.Domain.Temps;

public sealed record FeuilleDHeuresValidee(FeuilleDHeuresId FeuilleDHeuresId, EmployeId EmployeId, MoisPaie Mois, int Minutes, DateTimeOffset OccurredAt) : IDomainEvent;
