using Finance.Application.Abstractions;
using Finance.Domain.Tarification;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class GrilleTarifaireRepository(FinanceDbContext db) : IGrilleTarifaireRepository
{
    public void Add(GrilleTarifaire grille) => db.Set<GrilleTarifaire>().Add(grille);

    public Task<GrilleTarifaire?> PublieePourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken) =>
        db.Set<GrilleTarifaire>().SingleOrDefaultAsync(g => g.PublieeLe != null && g.AnneeScolaire == anneeScolaire && g.Niveau == niveau, cancellationToken);

    public Task<GrilleTarifaire?> BrouillonPourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken) =>
        db.Set<GrilleTarifaire>().SingleOrDefaultAsync(g => g.PublieeLe == null && g.AnneeScolaire == anneeScolaire && g.Niveau == niveau, cancellationToken);
}
