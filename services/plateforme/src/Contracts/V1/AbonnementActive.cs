namespace Plateforme.Contracts.V1;

/// <summary>Topic abonnement : PrixParEleve en XOF (Devise).</summary>
public sealed record AbonnementActive(Guid AbonnementId, Guid EcoleId, Guid OffreId, long PrixParEleve, string Devise, int QuotaSmsMensuel, DateOnly Debut, DateOnly Fin, DateTimeOffset ActiveLe);
