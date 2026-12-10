using VieScolaire.Domain.EmploiDuTemps;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Application.Abstractions;

/// <summary>Dépôts de l'école courante.</summary>
public interface IEmploiDuTempsRepository
{
    void Add(Edt emploiDuTemps);

    Task<Edt?> GetAsync(EmploiDuTempsId id, CancellationToken cancellationToken);

    Task<Edt?> DeLaClasseAsync(Guid classe, Guid anneeScolaire, CancellationToken cancellationToken);

    Task<IReadOnlyList<Edt>> PubliesAsync(CancellationToken cancellationToken);
}
