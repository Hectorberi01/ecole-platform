namespace Plateforme.Contracts.V1;

/// <summary>Topic ecole-cliente : Identite crée l'école avec CET identifiant. Pays = code ISO à 2 lettres. GroupeScolaireId : écoles d'un même fondateur.</summary>
public sealed record EcoleProvisionnee(Guid EcoleId, string Nom, string Ville, string Pays, DateTimeOffset ProvisionneeLe, Guid? GroupeScolaireId = null);
