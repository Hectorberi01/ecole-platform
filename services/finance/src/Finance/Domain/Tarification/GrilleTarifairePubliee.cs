using BuildingBlocks.Domain;

namespace Finance.Domain.Tarification;

public sealed record GrilleTarifairePubliee(GrilleTarifaireId GrilleTarifaireId, Guid AnneeScolaireId, string Niveau, Money TotalObligatoire, DateTimeOffset OccurredAt) : IDomainEvent;
