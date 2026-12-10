using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

/// <summary>L'élève a quitté l'école en cours d'année : sa place dans la classe se libère.</summary>
public sealed record InscriptionTransferee(InscriptionId InscriptionId, EleveId EleveId, ClasseId ClasseId, DateTimeOffset OccurredAt) : IDomainEvent;
