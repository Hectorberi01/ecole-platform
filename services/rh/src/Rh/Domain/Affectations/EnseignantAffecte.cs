using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Affectations;

public sealed record EnseignantAffecte(AffectationId AffectationId, EmployeId EmployeId, Guid? Utilisateur, Guid ClasseId, string Matiere, Guid AnneeScolaireId, DateTimeOffset OccurredAt) : IDomainEvent;
