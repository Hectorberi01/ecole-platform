using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

/// <summary>Transfert de l'élève : échéances futures annulées, solde dû conservé.</summary>
public sealed record EcheancesAnnulees(EcheancierId EcheancierId, Guid EleveId, int Nombre, Money MontantAnnule, DateTimeOffset OccurredAt) : IDomainEvent;
