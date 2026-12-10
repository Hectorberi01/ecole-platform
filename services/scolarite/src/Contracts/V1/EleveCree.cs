namespace Scolarite.Contracts.V1;

/// <summary>Topic eleve : dossier créé dans l'école. IdentiteEleveId relie les dossiers d'un même élève entre écoles.</summary>
public sealed record EleveCree(Guid EleveId, Guid IdentiteEleveId, string Matricule, DateTimeOffset CreeLe, string Nom, string Prenoms);
