using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

public sealed record InscriptionAnnulee(
    InscriptionId InscriptionId, EleveId EleveId, AnneeScolaireId AnneeScolaireId, bool EtaitValidee, string Motif, DateTimeOffset OccurredAt) : IDomainEvent;
