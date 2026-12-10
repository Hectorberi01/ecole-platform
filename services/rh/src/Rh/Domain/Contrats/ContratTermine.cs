using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Contrats;

public sealed record ContratTermine(ContratId ContratId, EmployeId EmployeId, DateOnly Fin, DateTimeOffset OccurredAt) : IDomainEvent;
