namespace Evaluation.Contracts.V1;

/// <summary>Topic bulletin-recu.</summary>
public sealed record BulletinRecuEnregistre(Guid BulletinRecuId, Guid EleveId, bool PrisEnCompte, DateTimeOffset EnregistreLe);
