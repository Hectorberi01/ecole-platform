namespace Administratif.Contracts.V1;

/// <summary>Topic carte-eleve : Version > 1 pour une réimpression.</summary>
public sealed record CarteEleveEmise(Guid CarteId, Guid EleveId, Guid AnneeScolaireId, int Version);
