using BuildingBlocks.Domain;

namespace Finance.Domain.Encaissement;

/// <summary>Contre-écriture : les imputations sont retirées de l'échéancier, le reçu reste visible.</summary>
public sealed record RecuAnnule(PaiementId PaiementId, Guid EleveId, string NumeroRecu, Money Montant, ModePaiement Mode, DateTimeOffset OccurredAt) : IDomainEvent;
