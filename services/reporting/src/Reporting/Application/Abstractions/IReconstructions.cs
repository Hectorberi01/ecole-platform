using BuildingBlocks.Domain;

namespace Reporting.Application.Abstractions;

/// <summary>Demandes de reconstruction des projections, traitées une à une en arrière-plan.</summary>
public interface IReconstructions
{
    /// <summary>Sans école : toutes les écoles déjà vues par le service.</summary>
    Guid Demander(EcoleId? ecole);

    Task<ReconstructionDto?> ObtenirAsync(Guid id, CancellationToken cancellationToken);
}
