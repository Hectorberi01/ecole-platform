using BuildingBlocks.Domain;
using Finance.Domain.Facturation;

namespace Finance.Domain.Encaissement;

public sealed record PaiementRecu(
    PaiementId PaiementId, EcheancierId EcheancierId, Guid EleveId, Money Montant, ModePaiement Mode, Operateur? Operateur, string? ReferenceOperateur, string NumeroRecu, DateTimeOffset OccurredAt)
    : IDomainEvent;
