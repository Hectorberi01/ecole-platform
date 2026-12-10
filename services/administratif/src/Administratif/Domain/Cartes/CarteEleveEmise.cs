using BuildingBlocks.Domain;

namespace Administratif.Domain.Cartes;

public sealed record CarteEleveEmise(CarteEleveId CarteEleveId, Guid EleveId, Guid AnneeScolaireId, int Version, DateTimeOffset OccurredAt) : IDomainEvent;
