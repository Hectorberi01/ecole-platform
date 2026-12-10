using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

public sealed record EleveChangeDeClasse(
    InscriptionId InscriptionId, EleveId EleveId, ClasseId AncienneClasseId, ClasseId NouvelleClasseId, DateTimeOffset OccurredAt) : IDomainEvent;
