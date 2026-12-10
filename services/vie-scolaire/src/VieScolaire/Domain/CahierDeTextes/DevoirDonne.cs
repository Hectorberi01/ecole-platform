using BuildingBlocks.Domain;

namespace VieScolaire.Domain.CahierDeTextes;

public sealed record DevoirDonne(EntreeCahierDeTextesId EntreeId, DevoirId DevoirId, Guid ClasseId, string Matiere, DateOnly DateRemise, DateTimeOffset OccurredAt) : IDomainEvent;
