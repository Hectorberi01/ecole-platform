using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

public sealed record InscriptionDemandee(
    InscriptionId InscriptionId, Guid TenantId, EleveId EleveId, AnneeScolaireId AnneeScolaireId, ClasseId ClasseId, TypeInscription Type, DateTimeOffset OccurredAt)
    : IDomainEvent;
