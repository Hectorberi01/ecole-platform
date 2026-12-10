namespace Administratif.Contracts.V1;

/// <summary>Topic archive.</summary>
public sealed record DossierArchiveMisAJour(Guid DossierArchiveId, Guid EleveId, int NombreElements);
