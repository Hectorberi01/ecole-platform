using BuildingBlocks.Domain;

namespace Rh.Domain.Personnel;

public sealed record PersonnelEmbauche(EmployeId EmployeId, Guid? Utilisateur, TypePoste TypePoste, DateOnly DateEmbauche, DateTimeOffset OccurredAt) : IDomainEvent;
