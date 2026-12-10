using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class SeanceRepository(VieScolaireDbContext db) : ISeanceRepository
{
    public void Add(Seance seance) => db.Set<Seance>().Add(seance);

    public Task<Seance?> GetAsync(SeanceId id, CancellationToken cancellationToken) => db.Set<Seance>().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> ExisteAsync(Guid classe, DateOnly date, TimeOnly debut, CancellationToken cancellationToken) =>
        db.Set<Seance>().AnyAsync(s => s.Classe == classe && s.Date == date && s.Horaire.Debut == debut, cancellationToken);
}
