using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class BulletinRepository(EvaluationDbContext db) : IBulletinRepository
{
    public void Add(Bulletin bulletin) => db.Set<Bulletin>().Add(bulletin);

    public Task<Bulletin?> GetAsync(BulletinId id, CancellationToken cancellationToken) => db.Set<Bulletin>().SingleOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Bulletin>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        await db.Set<Bulletin>().Where(b => b.Classe == classe && b.Periode == periode).ToListAsync(cancellationToken);

    public Task<Bulletin?> DeLEleveAsync(Guid eleve, Guid periode, CancellationToken cancellationToken) =>
        db.Set<Bulletin>().SingleOrDefaultAsync(b => b.Eleve == eleve && b.Periode == periode, cancellationToken);

    /// <summary>
    /// Bulletins publiés d'une autre école : la policy RLS dossier_transfert ne rend visibles que ceux de cet élève
    /// (variables locales à la transaction).
    /// </summary>
    public async Task<IReadOnlyList<Bulletin>> PubliesDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken)
    {
        var transactionPropre = db.Database.CurrentTransaction is null ? await db.Database.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            await db.PremierAsync<string>(
                "SELECT set_config('app.dossier_ecole', @ecole, true), set_config('app.dossier_eleve', @eleve, true)",
                new { ecole = ecole.Value.ToString(), eleve = eleve.ToString() },
                cancellationToken);
            var bulletins = await db.Set<Bulletin>().IgnoreQueryFilters()
                .Where(b => b.TenantId == ecole.Value && b.Eleve == eleve && b.Statut == StatutBulletin.Publie)
                .Include(b => b.Lignes)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            if (transactionPropre is not null)
            {
                await transactionPropre.CommitAsync(cancellationToken);
            }

            return bulletins;
        }
        finally
        {
            if (transactionPropre is not null)
            {
                await transactionPropre.DisposeAsync();
            }
        }
    }
}
