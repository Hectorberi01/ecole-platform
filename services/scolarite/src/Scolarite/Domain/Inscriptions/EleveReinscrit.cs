using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

/// <summary>Inscription validée pour un élève déjà inscrit une année précédente dans l'école.</summary>
public sealed record EleveReinscrit(
    InscriptionId InscriptionId, Guid TenantId, EleveId EleveId, AnneeScolaireId AnneeScolaireId, ClasseId ClasseId, DateTimeOffset OccurredAt)
    : IDomainEvent;
