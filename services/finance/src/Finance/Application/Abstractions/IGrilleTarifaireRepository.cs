using Finance.Domain.Tarification;

namespace Finance.Application.Abstractions;

/// <summary>Dépôts de l'école courante.</summary>
public interface IGrilleTarifaireRepository
{
    void Add(GrilleTarifaire grille);

    Task<GrilleTarifaire?> PublieePourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken);

    Task<GrilleTarifaire?> BrouillonPourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken);
}
