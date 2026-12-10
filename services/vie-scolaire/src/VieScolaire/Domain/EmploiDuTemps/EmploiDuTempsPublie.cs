using BuildingBlocks.Domain;

namespace VieScolaire.Domain.EmploiDuTemps;

public sealed record EmploiDuTempsPublie(EmploiDuTempsId EmploiDuTempsId, Guid ClasseId, int NombreCreneaux, DateTimeOffset OccurredAt) : IDomainEvent;
