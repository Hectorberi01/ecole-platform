using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Contrats;

public sealed record ContratSigne(ContratId ContratId, EmployeId EmployeId, TypeContrat Type, DateOnly Debut, DateOnly? Fin, DateTimeOffset OccurredAt) : IDomainEvent;
