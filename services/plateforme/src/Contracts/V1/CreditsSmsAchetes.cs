namespace Plateforme.Contracts.V1;

/// <summary>Topic credits-sms : Communication met à jour le quota de l'école.</summary>
public sealed record CreditsSmsAchetes(Guid PortefeuilleId, Guid EcoleId, int Credits, int Solde, DateTimeOffset AchetesLe);
