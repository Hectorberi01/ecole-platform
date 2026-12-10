using BuildingBlocks.Domain;
using Finance.Domain.Facturation;

namespace Finance.Domain.Encaissement;

/// <summary>Les frais d'inscription sont soldés : Scolarite valide l'inscription (SC-04). Levé par l'échéancier.</summary>
public sealed record FraisInscriptionPayes(EcheancierId EcheancierId, Guid EleveId, Guid InscriptionId, DateTimeOffset OccurredAt) : IDomainEvent;
