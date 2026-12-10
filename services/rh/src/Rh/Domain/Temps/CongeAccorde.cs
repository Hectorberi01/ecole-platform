using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Temps;

public sealed record CongeAccorde(CongeId CongeId, EmployeId EmployeId, TypeConge Type, DateOnly Debut, DateOnly Fin, DateTimeOffset OccurredAt) : IDomainEvent;
