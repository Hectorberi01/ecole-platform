using Communication.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>
/// Parents : téléphone du tuteur, compte parent s'il est lié (sinon l'identifiant du tuteur tient lieu de destinataire).
/// </summary>
internal sealed class AnnuaireContacts(CommunicationDbContext db) : IAnnuaireContacts
{
    public async Task<Contact?> ContactAsync(Guid utilisateur, CancellationToken cancellationToken)
    {
        var compte = await db.Set<ContactUtilisateur>().AsNoTracking().SingleOrDefaultAsync(c => c.Id == utilisateur, cancellationToken);
        return compte is null ? null : new Contact(compte.Id, true, compte.Telephone, compte.Email);
    }

    public Task<IReadOnlyList<Contact>> ParentsDeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        ParentsAsync(db.Set<TuteurConnu>().Where(t => t.Eleve == eleve), cancellationToken);

    public Task<IReadOnlyList<Contact>> ParentsDeLaClasseAsync(Guid classe, CancellationToken cancellationToken)
    {
        var eleves = db.Set<EleveConnu>().Where(e => e.Classe == classe).Select(e => e.Id);
        return ParentsAsync(db.Set<TuteurConnu>().Where(t => eleves.Contains(t.Eleve)), cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> ParentsAvecCompteAsync(IReadOnlyCollection<Guid> utilisateurs, CancellationToken cancellationToken) =>
        await db.Set<TuteurConnu>()
            .Where(t => t.Utilisateur != null && utilisateurs.Contains(t.Utilisateur.Value))
            .Select(t => t.Utilisateur!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Contact>> DirectionAsync(CancellationToken cancellationToken)
    {
        var lignes = await (
            from m in db.Set<MembreDirection>()
            join c in db.Set<ContactUtilisateur>() on m.Utilisateur equals c.Id into comptes
            from c in comptes.DefaultIfEmpty()
            select new { m.Utilisateur, Telephone = c == null ? null : c.Telephone, Email = c == null ? null : c.Email }).AsNoTracking().ToListAsync(cancellationToken);
        return lignes.DistinctBy(l => l.Utilisateur).Select(l => new Contact(l.Utilisateur, true, l.Telephone, l.Email)).ToList();
    }

    public async Task<string?> NomEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var connu = await db.Set<EleveConnu>().AsNoTracking().SingleOrDefaultAsync(e => e.Id == eleve, cancellationToken);
        return connu?.Nom is null ? null : $"{connu.Prenoms} {connu.Nom}".Trim();
    }

    // Un parent de plusieurs enfants de la classe n'est contacté qu'une fois.
    private async Task<IReadOnlyList<Contact>> ParentsAsync(IQueryable<TuteurConnu> tuteurs, CancellationToken cancellationToken)
    {
        var lignes = await (
            from t in tuteurs
            join c in db.Set<ContactUtilisateur>() on t.Utilisateur equals (Guid?)c.Id into comptes
            from c in comptes.DefaultIfEmpty()
            select new { t.Tuteur, t.Utilisateur, t.Telephone, Email = c == null ? null : c.Email }).AsNoTracking().ToListAsync(cancellationToken);
        return lignes
            .GroupBy(l => l.Utilisateur ?? l.Tuteur)
            .Select(g => g.First())
            .Select(l => new Contact(l.Utilisateur ?? l.Tuteur, l.Utilisateur is not null, l.Telephone, l.Email))
            .ToList();
    }
}
