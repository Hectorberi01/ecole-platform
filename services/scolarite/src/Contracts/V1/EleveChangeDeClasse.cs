namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : l'élève change de classe pendant l'année.</summary>
public sealed record EleveChangeDeClasse(Guid InscriptionId, Guid EleveId, Guid AncienneClasseId, Guid NouvelleClasseId, DateTimeOffset ChangeLe);
