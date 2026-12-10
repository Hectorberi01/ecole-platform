namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : frais payés, l'élève déjà connu de l'école est réinscrit.</summary>
public sealed record EleveReinscrit(Guid EleveId, Guid InscriptionId, Guid ClasseId, Guid AnneeScolaireId, DateTimeOffset ReinscritLe);
