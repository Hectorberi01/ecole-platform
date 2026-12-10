namespace Identite.Contracts.V1;

/// <summary>Topic utilisateur.</summary>
public sealed record UtilisateurDebloque(Guid UtilisateurId, DateTimeOffset DebloqueLe);
