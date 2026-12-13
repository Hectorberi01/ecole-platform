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
    /// Bulletins publiés d'une autre école : la lecture élargie de la RLS (dossier de transfert) ne rend visibles que ceux de cet élève,
    /// le temps de la lecture (SESSION_CONTEXT).
    /// </summary>
    public Task<IReadOnlyList<Bulletin>> PubliesDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken) =>
        db.AvecContexteAsync(EvaluationDbContext.CleDossierEcole, ecole.Value, () =>
            db.AvecContexteAsync<IReadOnlyList<Bulletin>>(EvaluationDbContext.CleDossierEleve, eleve, async () =>
                await db.Set<Bulletin>().IgnoreQueryFilters()
                    .Where(b => b.TenantId == ecole.Value && b.Eleve == eleve && b.Statut == StatutBulletin.Publie)
                    .Include(b => b.Lignes)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken),
                cancellationToken),
            cancellationToken);
}
