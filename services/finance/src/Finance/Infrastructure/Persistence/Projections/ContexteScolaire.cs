using Finance.Application.Abstractions;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>
/// Contexte de facturation tiré des projections. Hypothèses : date limite d'une tranche = début de période + 14 jours ;
/// enfant du personnel et boursier : non (aucune source pour l'instant) ; frais facultatifs : aucun.
/// </summary>
internal sealed class ContexteScolaire(FinanceDbContext db) : IContexteScolaire
{
    public const int JoursAvantDateLimite = 14;

    public async Task<(string Niveau, SituationEleve Situation)?> PourAsync(Guid eleve, Guid classe, CancellationToken cancellationToken)
    {
        var niveau = await db.Set<ClasseConnue>().Where(c => c.Id == classe).Select(c => c.Niveau).SingleOrDefaultAsync(cancellationToken);
        if (niveau is null)
        {
            return null;
        }

        // Rang : 1 + frères et sœurs (tuteur commun) dont le compte a été ouvert avant.
        var tuteurs = db.Set<LienTuteur>().Where(l => l.Eleve == eleve).Select(l => l.Tuteur);
        var fratrie = db.Set<LienTuteur>().Where(l => tuteurs.Contains(l.Tuteur) && l.Eleve != eleve).Select(l => l.Eleve).Distinct();
        var ouvert = await db.Set<CompteEleve>().Where(c => c.EleveId == eleve).Select(c => (DateTimeOffset?)c.OuvertLe).SingleOrDefaultAsync(cancellationToken);
        var aines = ouvert is null ? 0 : await db.Set<CompteEleve>().CountAsync(c => fratrie.Contains(c.EleveId) && c.OuvertLe < ouvert, cancellationToken);
        return (niveau, new SituationEleve(aines + 1, false, false, []));
    }

    public async Task<IReadOnlyList<DateOnly>> DatesTranchesAsync(Guid anneeScolaire, CancellationToken cancellationToken)
    {
        var annee = await db.Set<AnneeConnue>().AsNoTracking().SingleOrDefaultAsync(a => a.Id == anneeScolaire, cancellationToken);
        return annee is null ? [] : annee.DebutsPeriodes.Order().Select(d => d.AddDays(JoursAvantDateLimite)).ToList();
    }
}
