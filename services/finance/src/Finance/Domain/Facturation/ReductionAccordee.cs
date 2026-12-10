using BuildingBlocks.Domain;
using Finance.Domain.Tarification;

namespace Finance.Domain.Facturation;

public sealed record ReductionAccordee(EcheancierId EcheancierId, Guid Eleve, TypeFrais Type, Money Montant, string Motif, DateTimeOffset OccurredAt) : IDomainEvent;
