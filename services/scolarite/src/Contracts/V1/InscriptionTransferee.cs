namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : l'élève a quitté l'école en cours d'année, sa place se libère.</summary>
public sealed record InscriptionTransferee(Guid InscriptionId, Guid EleveId, Guid ClasseId, DateTimeOffset TransfereeLe);
