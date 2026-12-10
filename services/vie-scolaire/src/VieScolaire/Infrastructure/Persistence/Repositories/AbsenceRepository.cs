using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class AbsenceRepository(VieScolaireDbContext db) : IAbsenceRepository
{
    public void Add(Absence absence) => db.Set<Absence>().Add(absence);

    public Task<Absence?> GetAsync(AbsenceId id, CancellationToken cancellationToken) => db.Set<Absence>().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<Absence?> DeLaSeanceAsync(SeanceId seance, Guid eleve, CancellationToken cancellationToken) =>
        db.Set<Absence>().SingleOrDefaultAsync(a => a.Seance == seance && a.Eleve == eleve, cancellationToken);
}
