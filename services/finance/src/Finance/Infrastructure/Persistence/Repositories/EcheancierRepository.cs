using Finance.Application.Abstractions;
using Finance.Domain.Facturation;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class EcheancierRepository(FinanceDbContext db) : IEcheancierRepository
{
    public void Add(Echeancier echeancier) => db.Set<Echeancier>().Add(echeancier);

    public Task<Echeancier?> GetAsync(EcheancierId id, CancellationToken cancellationToken) =>
        db.Set<Echeancier>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<Echeancier?> DeLInscriptionAsync(Guid inscription, CancellationToken cancellationToken) =>
        db.Set<Echeancier>().SingleOrDefaultAsync(e => e.Inscription == inscription, cancellationToken);

    public async Task<IReadOnlyList<Echeancier>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        await db.Set<Echeancier>().Where(e => e.Eleve == eleve).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Echeancier>> AvecEcheancesDepasseesAsync(DateOnly aujourdhui, CancellationToken cancellationToken) =>
        await db.Set<Echeancier>()
            .Where(e => e.Echeances.Any(x => x.Statut == StatutEcheance.AVenir && x.DateLimite < aujourdhui))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Echeancier>> AvecRetardsAsync(CancellationToken cancellationToken) =>
        await db.Set<Echeancier>().Where(e => e.Echeances.Any(x => x.Statut == StatutEcheance.EnRetard)).ToListAsync(cancellationToken);
}
