using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Application.Abstractions;

public interface IAbsenceRepository
{
    void Add(Absence absence);

    Task<Absence?> GetAsync(AbsenceId id, CancellationToken cancellationToken);

    Task<Absence?> DeLaSeanceAsync(SeanceId seance, Guid eleve, CancellationToken cancellationToken);
}
