using BuildingBlocks.Domain;

namespace Administratif.Domain.Archives;

public sealed record DossierArchiveMisAJour(DossierArchiveId DossierArchiveId, Guid EleveId, int NombreElements, DateTimeOffset OccurredAt) : IDomainEvent;
