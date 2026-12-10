namespace Scolarite.Contracts.V1;

/// <summary>Topic eleve : Lien = Pere, Mere, TuteurLegal, GrandParent, OncleOuTante ou Autre. Nom et téléphone servent au compte parent (Identite).</summary>
public sealed record TuteurRattache(Guid EleveId, Guid TuteurId, string Lien, string NomTuteur, string Telephone, DateTimeOffset RattacheLe);
