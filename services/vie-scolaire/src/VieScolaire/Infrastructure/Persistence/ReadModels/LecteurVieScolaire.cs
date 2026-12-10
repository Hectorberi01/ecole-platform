using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;

namespace VieScolaire.Infrastructure.Persistence.ReadModels;

/// <summary>Emploi du temps (avec sa version xmin pour l'ETag), absents du jour et devoirs à faire (SQL, école courante).</summary>
internal sealed class LecteurVieScolaire(VieScolaireDbContext db, ITenantContext tenant) : ILecteurVieScolaire
{
    public async Task<EmploiDuTempsDto?> EmploiDuTempsAsync(Guid classe, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), classe };
        var edt = await db.PremierAsync<LigneEdt>(
            "SELECT id, classe_id, xmin::text::bigint AS version FROM emplois_du_temps WHERE tenant_id = @tenant AND classe_id = @classe ORDER BY id DESC LIMIT 1",
            parametres,
            cancellationToken);
        if (edt is null)
        {
            return null;
        }

        var creneaux = await db.ListeAsync<CreneauDto>(
            """
            SELECT jour, debut, fin, matiere, enseignant_id AS enseignant, salle
            FROM creneaux WHERE emploi_du_temps_id = @id
            ORDER BY array_position(ARRAY['Lundi','Mardi','Mercredi','Jeudi','Vendredi','Samedi']::text[], jour::text), debut
            """,
            new { id = edt.Id },
            cancellationToken);
        return new EmploiDuTempsDto(edt.Id, edt.ClasseId, creneaux.ToList(), (uint)edt.Version);
    }

    public async Task<IReadOnlyList<AbsentDto>> AbsentsAsync(DateOnly jour, CancellationToken cancellationToken) =>
        await db.ListeAsync<AbsentDto>(
            """
            SELECT a.id AS absence_id, a.eleve_id, a.classe_id, s.matiere, s.debut, a.statut
            FROM absences a JOIN seances s ON s.id = a.seance_id
            WHERE a.tenant_id = @tenant AND a.date = @jour AND a.statut <> 'ConvertieEnRetard'
            ORDER BY s.debut, a.classe_id
            """,
            new { tenant = tenant.RequireTenantId(), jour },
            cancellationToken);

    public async Task<IReadOnlyList<DevoirDto>> DevoirsAsync(Guid classe, DateOnly aPartirDu, CancellationToken cancellationToken) =>
        await db.ListeAsync<DevoirDto>(
            """
            SELECT d.id AS devoir_id, c.matiere, d.consigne, d.remise
            FROM devoirs d JOIN cahier_textes c ON c.id = d.entree_cahier_de_textes_id
            WHERE c.tenant_id = @tenant AND c.classe_id = @classe AND d.remise >= @aPartirDu
            ORDER BY d.remise, c.matiere
            """,
            new { tenant = tenant.RequireTenantId(), classe, aPartirDu },
            cancellationToken);

    private sealed record LigneEdt(Guid Id, Guid ClasseId, long Version);
}
