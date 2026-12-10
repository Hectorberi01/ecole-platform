namespace Administratif.Contracts.V1;

/// <summary>Topic document : la vérification par QR renvoie « annulé ».</summary>
public sealed record DocumentAnnule(Guid DocumentId, string Numero, DateTimeOffset AnnuleLe);
