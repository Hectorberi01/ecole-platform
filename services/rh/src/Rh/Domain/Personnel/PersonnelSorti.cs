using BuildingBlocks.Domain;

namespace Rh.Domain.Personnel;

public sealed record PersonnelSorti(EmployeId EmployeId, DateOnly DateSortie, Guid? Utilisateur, DateTimeOffset OccurredAt) : IDomainEvent;
