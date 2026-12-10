namespace Identite.Contracts.V1;

/// <summary>Topic utilisateur : ModeConnexion = TelephoneOtp ou EmailMotDePasse.</summary>
public sealed record UtilisateurCree(Guid UtilisateurId, string ModeConnexion, DateTimeOffset CreeLe, string? Telephone = null, string? Email = null);
