using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

/// <summary>Frais facturés après la création de l'échéancier (frais facultatif choisi en cours d'année).</summary>
public sealed record FraisAjoutes(EcheancierId EcheancierId, Guid EleveId, Money Montant, int NombreEcheances, DateTimeOffset OccurredAt) : IDomainEvent;
