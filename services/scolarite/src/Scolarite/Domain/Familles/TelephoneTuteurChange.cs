using BuildingBlocks.Domain;

namespace Scolarite.Domain.Familles;

/// <summary>AncienCompte : compte parent lié à l'ancien numéro (nul si aucun).</summary>
public sealed record TelephoneTuteurChange(TuteurId TuteurId, Guid? AncienCompte, DateTimeOffset OccurredAt) : IDomainEvent;
