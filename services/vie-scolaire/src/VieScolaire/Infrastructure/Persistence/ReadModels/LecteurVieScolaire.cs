using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using System.Text.Json;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;
using VieScolaire.Application.Discipline.Queries.ListerIncidents;
using VieScolaire.Application.Discipline.Queries.ListerSanctions;
using VieScolaire.Application.Echanges;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;
using VieScolaire.Application.Presences.Queries.ListerAbsences;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Infrastructure.Persistence.ReadModels;

/// <summary>Emplois du temps (version de ligne pour l'ETag), séances, présences, discipline et devoirs (SQL, école courante).</summary>
internal sealed class LecteurVieScolaire(VieScolaireDbContext db, ITenantContext tenant) : ILecteurVieScolaire
{
    public async Task<EmploiDuTempsDto?> EmploiDuTempsAsync(Guid classe, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), classe };
        var edt = await db.PremierAsync<LigneEdt>(
            "SELECT TOP (1) id, classe_id, CAST(version_ligne AS bigint) AS version FROM emplois_du_temps WHERE tenant_id = @tenant AND classe_id = @classe ORDER BY id DESC",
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
            ORDER BY CASE jour WHEN 'Lundi' THEN 1 WHEN 'Mardi' THEN 2 WHEN 'Mercredi' THEN 3 WHEN 'Jeudi' THEN 4 WHEN 'Vendredi' THEN 5 WHEN 'Samedi' THEN 6 ELSE 7 END, debut
            """,
            new { id = edt.Id },
            cancellationToken);
        return new EmploiDuTempsDto(edt.Id, edt.ClasseId, creneaux.ToList(), (ulong)edt.Version);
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

    public async Task<IReadOnlyList<EntreeCahierDto>> CahierAsync(DateOnly du, DateOnly au, CancellationToken cancellationToken) =>
        await db.ListeAsync<EntreeCahierDto>(
            """
            SELECT c.id, c.classe_id, c.matiere, c.date, c.seance_id, c.contenu,
                   (SELECT TOP (1) d.consigne FROM devoirs d WHERE d.entree_cahier_de_textes_id = c.id ORDER BY d.remise) AS consigne,
                   (SELECT TOP (1) d.remise FROM devoirs d WHERE d.entree_cahier_de_textes_id = c.id ORDER BY d.remise) AS remise
            FROM cahier_textes c
            WHERE c.tenant_id = @tenant AND c.date BETWEEN @du AND @au
            ORDER BY c.date, c.classe_id
            """,
            new { tenant = tenant.RequireTenantId(), du, au },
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

    public async Task<IReadOnlyList<SeanceDto>> SeancesAsync(DateOnly du, DateOnly au, Guid? classe, CancellationToken cancellationToken) =>
        await db.ListeAsync<SeanceDto>(
            """
            SELECT s.id, s.classe_id, s.date, s.debut, s.fin, s.matiere, s.enseignant_id, s.statut,
                   CAST(CASE WHEN a.valide_le IS NOT NULL THEN 1 ELSE 0 END AS bit) AS appel_valide
            FROM seances s LEFT JOIN appels a ON a.seance_id = s.id
            WHERE s.tenant_id = @tenant AND s.date BETWEEN @du AND @au AND (@classe IS NULL OR s.classe_id = @classe)
            ORDER BY s.date, s.debut
            """,
            new { tenant = tenant.RequireTenantId(), du, au, classe },
            cancellationToken);

    public async Task<IReadOnlyList<CreneauClasseDto>> CreneauxAsync(CancellationToken cancellationToken) =>
        await db.ListeAsync<CreneauClasseDto>(
            """
            SELECT e.classe_id, c.jour, c.debut, c.fin, c.matiere, c.enseignant_id AS enseignant, c.salle,
                   CAST(CASE WHEN e.publie_le IS NOT NULL THEN 1 ELSE 0 END AS bit) AS publie
            FROM creneaux c
            JOIN (SELECT id, classe_id, publie_le, ROW_NUMBER() OVER (PARTITION BY classe_id ORDER BY id DESC) AS rang
                  FROM emplois_du_temps WHERE tenant_id = @tenant) e ON e.id = c.emploi_du_temps_id AND e.rang = 1
            ORDER BY e.classe_id, CASE c.jour WHEN 'Lundi' THEN 1 WHEN 'Mardi' THEN 2 WHEN 'Mercredi' THEN 3 WHEN 'Jeudi' THEN 4 WHEN 'Vendredi' THEN 5 WHEN 'Samedi' THEN 6 ELSE 7 END, c.debut
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);

    public async Task<IReadOnlyList<AbsenceDto>> AbsencesAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken) =>
        await db.ListeAsync<AbsenceDto>(
            """
            SELECT a.id, a.eleve_id, a.classe_id, a.seance_id, a.date, s.debut, s.fin, a.statut, a.justificatif_motif, a.motif_refus
            FROM absences a LEFT JOIN seances s ON s.id = a.seance_id
            WHERE a.tenant_id = @tenant AND (@depuis IS NULL OR a.date >= @depuis) AND (@eleve IS NULL OR a.eleve_id = @eleve)
            ORDER BY a.date DESC, s.debut
            """,
            new { tenant = tenant.RequireTenantId(), depuis, eleve },
            cancellationToken);

    public async Task<IReadOnlyList<IncidentDto>> IncidentsAsync(CancellationToken cancellationToken)
    {
        var lignes = await db.ListeAsync<LigneIncident>(
            "SELECT id, date, description, gravite, eleves FROM incidents WHERE tenant_id = @tenant ORDER BY date DESC",
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);
        return lignes
            .Select(l => new IncidentDto(l.Id, l.Date, l.Description, l.Gravite, string.IsNullOrEmpty(l.Eleves) ? [] : JsonSerializer.Deserialize<List<Guid>>(l.Eleves) ?? []))
            .ToList();
    }

    public async Task<IReadOnlyList<SanctionDto>> SanctionsAsync(CancellationToken cancellationToken)
    {
        var sanctions = await db.ListeAsync<SanctionDto>(
            """
            SELECT id, eleve_id, incident_id, type, duree_jours, debut, statut, motif_annulation
            FROM sanctions WHERE tenant_id = @tenant ORDER BY debut DESC
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);
        return sanctions.Select(x => x with { Type = Enum.Parse<TypeSanction>(x.Type).VersDto().ToString() }).ToList();
    }

    private sealed record LigneEdt(Guid Id, Guid ClasseId, long Version);

    private sealed record LigneIncident(Guid Id, DateOnly Date, string Description, int Gravite, string? Eleves);
}
