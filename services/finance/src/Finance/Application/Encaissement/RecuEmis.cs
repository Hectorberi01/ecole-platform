namespace Finance.Application.Encaissement;

/// <summary>Jeton : à mettre dans le QR du reçu pour la vérification publique.</summary>
public sealed record RecuEmis(Guid PaiementId, string NumeroRecu, string Jeton);
