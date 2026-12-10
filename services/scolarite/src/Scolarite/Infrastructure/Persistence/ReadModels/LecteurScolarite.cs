using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;
using Scolarite.Application.Referentiel.Queries.ListerClasses;

namespace Scolarite.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures SQL de l'école courante (RLS, et filtre tenant explicite en plus).</summary>
internal sealed class LecteurScolarite(ScolariteDbContext db, ITenantContext tenant) : ILecteurScolarite
{
    // Inscription en cours la plus récente de l'élève.
    private const string InscriptionEnCours = """
        LEFT JOIN LATERAL (
            SELECT i.classe_id, i.annee_scolaire_id FROM ecole.inscriptions i
            WHERE i.eleve_id = e.id AND i.statut IN ('Demandee', 'Validee')
            ORDER BY i.demandee_le DESC LIMIT 1) i ON true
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
              AND (@classe::uuid IS NULL OR i.classe_id = @classe)
              AND (@annee::uuid IS NULL OR i.annee_scolaire_id = @annee)
              AND (@recherche::text IS NULL OR concat_ws(' ', e.nom, e.prenoms, e.matricule) ILIKE @recherche)
            """;
        var total = await db.PremierAsync<int>($"SELECT count(*)::int FROM ecole.eleves e {InscriptionEnCours} {filtre}", parametres, cancellationToken);
        var lignes = await db.ListeAsync<EleveResumeDto>(
            $"""
            SELECT e.id, e.matricule, e.nom, e.prenoms, c.nom AS classe, e.reinscription_proposee_le IS NOT NULL AS reinscription_proposee
            FROM ecole.eleves e {InscriptionEnCours} {filtre}
            ORDER BY e.nom, e.prenoms, e.id
            LIMIT @taille OFFSET @saut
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
            SELECT e.id, e.matricule, ie.identifiant AS identifiant_plateforme, e.nom, e.prenoms, e.sexe, e.date_naissance, e.lieu_naissance, c.nom AS classe
            FROM ecole.eleves e
            JOIN global.identites_eleves ie ON ie.id = e.identite_eleve_id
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
            fiche.LieuNaissance, fiche.Classe, tuteurs.ToList());
    }

    public async Task<IReadOnlyList<ClasseDto>> ClassesAsync(Guid? annee, CancellationToken cancellationToken) =>
        await db.ListeAsync<ClasseDto>(
            """
            SELECT c.id, c.annee_scolaire_id, c.niveau, c.serie, c.nom, c.capacite,
                   (SELECT count(*) FROM ecole.inscriptions i WHERE i.classe_id = c.id AND i.statut IN ('Demandee', 'Validee'))::int AS effectif,
                   c.statut
            FROM ecole.classes c
            WHERE c.tenant_id = @tenant AND (@annee::uuid IS NULL OR c.annee_scolaire_id = @annee)
            ORDER BY c.niveau, c.nom
            """,
            new { tenant = tenant.RequireTenantId(), annee },
            cancellationToken);

    private sealed record LigneFiche(
        Guid Id, string Matricule, string IdentifiantPlateforme, string Nom, string Prenoms, string Sexe, DateOnly DateNaissance, string? LieuNaissance, string? Classe);
}
