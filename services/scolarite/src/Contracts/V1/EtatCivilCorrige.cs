namespace Scolarite.Contracts.V1;

/// <summary>Topic eleve : l'état civil a été corrigé (relire le dossier via l'API, aucune donnée personnelle ici).</summary>
public sealed record EtatCivilCorrige(Guid EleveId, DateTimeOffset CorrigeLe, string Nom, string Prenoms);
