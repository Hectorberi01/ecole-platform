using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

/// <summary>Inscription validée pour un élève nouveau dans l'école (ou arrivé par transfert).</summary>
public sealed record EleveInscrit(
    InscriptionId InscriptionId, Guid TenantId, EleveId EleveId, AnneeScolaireId AnneeScolaireId, ClasseId ClasseId, bool ParTransfert, DateTimeOffset OccurredAt)
    : IDomainEvent;
