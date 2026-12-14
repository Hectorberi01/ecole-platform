using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;
using Scolarite.Application.Inscriptions.Queries.ListerInscriptions;
using Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;
using Scolarite.Application.Referentiel.Queries.ListerClasses;

namespace Scolarite.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures SQL de l'école courante (RLS, et filtre tenant explicite en plus).</summary>
internal sealed class LecteurScolarite(ScolariteDbContext db, ITenantContext tenant) : ILecteurScolarite
{
    // Inscription en cours la plus récente de l'élève.
    // Fin de la clé de stockage (nom de fichier unique) : change avec la photo.
    private const string VersionPhoto = "CASE WHEN e.photo IS NULL THEN NULL ELSE RIGHT(e.photo, 20) END";

    private const string InscriptionEnCours = """
        OUTER APPLY (
            SELECT TOP (1) i.classe_id, i.annee_scolaire_id FROM ecole.inscriptions i
            WHERE i.eleve_id = e.id AND i.statut IN ('Demandee', 'Validee')
            ORDER BY i.demandee_le DESC) i
        LEFT JOIN ecole.classes c ON c.id = i.classe_id
        """;

    public async Task<Page<EleveResumeDto>> RechercherElevesAsync(string? recherche, Guid? classe, Guid? annee, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var parametres = new
        {
            tenant = tenant.RequireTenantId(),
            recherche = recherche is null ? null : $"%{recherche}%",
            classe,
            annee,
            taille = pagination.Taille,
            saut = pagination.Saut,
        };
        const string filtre = """
            WHERE e.tenant_id = @tenant
              AND (@classe IS NULL OR i.classe_id = @classe)
              AND (@annee IS NULL OR i.annee_scolaire_id = @annee)
              AND (@recherche IS NULL OR CONCAT_WS(N' ', e.nom, e.prenoms, e.matricule) LIKE @recherche)
            """;
        var total = await db.PremierAsync<int>($"SELECT COUNT(*) FROM ecole.eleves e {InscriptionEnCours} {filtre}", parametres, cancellationToken);
        var lignes = await db.ListeAsync<EleveResumeDto>(
            $"""
            SELECT e.id, e.matricule, e.nom, e.prenoms, c.nom AS classe,
                   CAST(CASE WHEN e.reinscription_proposee_le IS NOT NULL THEN 1 ELSE 0 END AS bit) AS reinscription_proposee,
                   ie.identifiant AS identifiant_plateforme, e.sexe, e.date_naissance, e.lieu_naissance, i.classe_id,
                   {VersionPhoto} AS photo
            FROM ecole.eleves e {InscriptionEnCours}
            JOIN [global].identites_eleves ie ON ie.id = e.identite_eleve_id
            {filtre}
            ORDER BY e.nom, e.prenoms, e.id
            OFFSET @saut ROWS FETCH NEXT @taille ROWS ONLY
            """,
            parametres,
            cancellationToken);
        return new Page<EleveResumeDto>(lignes, total, pagination.Page, pagination.Taille);
    }

    public async Task<FicheEleveDto?> FicheEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), eleve };
        var fiche = await db.PremierAsync<LigneFiche>(
            $"""
            SELECT e.id, e.matricule, ie.identifiant AS identifiant_plateforme, e.nom, e.prenoms, e.sexe, e.date_naissance, e.lieu_naissance, c.nom AS classe,
                   {VersionPhoto} AS photo
            FROM ecole.eleves e
            JOIN [global].identites_eleves ie ON ie.id = e.identite_eleve_id
            {InscriptionEnCours}
            WHERE e.tenant_id = @tenant AND e.id = @eleve
            """,
            parametres,
            cancellationToken);
        if (fiche is null)
        {
            return null;
        }

        var tuteurs = await db.ListeAsync<TuteurDto>(
            """
            SELECT t.id, t.nom, t.prenoms, t.telephone, l.lien, l.contact_principal
            FROM ecole.liens_tuteurs l JOIN ecole.tuteurs t ON t.id = l.tuteur_id
            WHERE l.eleve_id = @eleve AND t.tenant_id = @tenant
            ORDER BY l.contact_principal DESC, t.nom
            """,
            parametres,
            cancellationToken);
        return new FicheEleveDto(
            fiche.Id, fiche.Matricule, fiche.IdentifiantPlateforme, fiche.Nom, fiche.Prenoms, fiche.Sexe, fiche.DateNaissance,
            fiche.LieuNaissance, fiche.Classe, tuteurs.ToList(), fiche.Photo);
    }

    public async Task<IReadOnlyList<ClasseDto>> ClassesAsync(Guid? annee, CancellationToken cancellationToken) =>
        await db.ListeAsync<ClasseDto>(
            """
            SELECT c.id, c.annee_scolaire_id, c.niveau, c.serie, c.nom, c.capacite,
                   (SELECT COUNT(*) FROM ecole.inscriptions i WHERE i.classe_id = c.id AND i.statut IN ('Demandee', 'Validee')) AS effectif,
                   c.statut
            FROM ecole.classes c
            WHERE c.tenant_id = @tenant AND (@annee IS NULL OR c.annee_scolaire_id = @annee)
            ORDER BY c.niveau, c.nom
            """,
            new { tenant = tenant.RequireTenantId(), annee },
            cancellationToken);

    public async Task<IReadOnlyList<InscriptionDto>> InscriptionsAsync(Guid? annee, CancellationToken cancellationToken) =>
        await db.ListeAsync<InscriptionDto>(
            """
            SELECT id, eleve_id, classe_id, annee_scolaire_id, type, statut, demandee_le, motif_annulation
            FROM ecole.inscriptions
            WHERE tenant_id = @tenant AND (@annee IS NULL OR annee_scolaire_id = @annee)
            ORDER BY demandee_le DESC
            """,
            new { tenant = tenant.RequireTenantId(), annee },
            cancellationToken);

    public async Task<IReadOnlyList<AnneeScolaireDto>> AnneesScolairesAsync(CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId() };
        var annees = await db.ListeAsync<LigneAnnee>(
            "SELECT id, debut, fin, statut FROM ecole.annees_scolaires WHERE tenant_id = @tenant ORDER BY debut DESC",
            parametres,
            cancellationToken);
        var periodes = await db.ListeAsync<LignePeriode>(
            "SELECT id, annee_scolaire_id, type, numero, debut, fin FROM ecole.periodes WHERE tenant_id = @tenant ORDER BY numero",
            parametres,
            cancellationToken);
        return annees
            .Select(a => new AnneeScolaireDto(
                a.Id,
                $"{a.Debut.Year}-{a.Debut.Year + 1}",
                a.Debut,
                a.Fin,
                a.Statut,
                periodes.Where(p => p.AnneeScolaireId == a.Id).Select(p => new PeriodeDto(p.Id, p.Type, p.Numero, p.Debut, p.Fin)).ToList()))
            .ToList();
    }

    private sealed record LigneFiche(
        Guid Id, string Matricule, string IdentifiantPlateforme, string Nom, string Prenoms, string Sexe, DateOnly DateNaissance, string? LieuNaissance, string? Classe, string? Photo);

    private sealed record LigneAnnee(Guid Id, DateOnly Debut, DateOnly Fin, string Statut);

    private sealed record LignePeriode(Guid Id, Guid AnneeScolaireId, string Type, int Numero, DateOnly Debut, DateOnly Fin);
}
