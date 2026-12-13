using BuildingBlocks.Application.Concurrence;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;

/// <summary>Version : ETag de la ressource, à renvoyer en If-Match sur PUT /classes/{classeId}/emploi-du-temps.</summary>
public sealed record EmploiDuTempsDto(Guid Id, Guid ClasseId, IReadOnlyList<CreneauDto> Creneaux, ulong Version) : IVersionne;
