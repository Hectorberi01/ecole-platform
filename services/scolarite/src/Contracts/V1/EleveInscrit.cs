namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : frais payés, l'élève (nouveau ou arrivé par transfert) est inscrit.</summary>
public sealed record EleveInscrit(Guid EleveId, Guid InscriptionId, Guid ClasseId, Guid AnneeScolaireId, bool ParTransfert, DateTimeOffset InscritLe);
