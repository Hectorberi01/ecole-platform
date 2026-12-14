namespace Identite.Contracts.V1;

/// <summary>Topic otp (rétention courte) : le code en clair part à Communication, qui l'envoie par e-mail.</summary>
public sealed record ReinitialisationMotDePasseDemandee(Guid DemandeId, string Email, string Code, DateTimeOffset ExpireLe);
