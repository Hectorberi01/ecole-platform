using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Application.Affectations.Queries.ListeAffectations;
using Rh.Application.Echanges;
using Rh.Application.Paie.Queries.PeriodesPaie;
using Rh.Application.Personnel.Queries.DossiersPersonnel;
using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.FeuillesHeures;
using Rh.Application.Temps.Queries.ListeConges;
using Rh.Application.Temps.Queries.MesHeures;
using Rh.Domain.Contrats;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Infrastructure.Persistence.ReadModels;

/// <summary>Personnel, temps et paie de l'école courante : SQL, ou EF pour déchiffrer salaires et montants de paie.</summary>
internal sealed class LecteurRh(RhDbContext db, ITenantContext tenant, TimeProvider temps) : ILecteurRh
{
    public async Task<IReadOnlyList<EmployeDto>> PersonnelAsync(bool actifsSeulement, CancellationToken cancellationToken)
    {
        var lignes = await db.ListeAsync<LigneEmploye>(
            """
            SELECT e.id, e.nom, e.prenoms, e.date_embauche, CAST(CASE WHEN e.statut = 'Actif' THEN 1 ELSE 0 END AS bit) AS actif,
                   (SELECT STRING_AGG(p.type, ',') WITHIN GROUP (ORDER BY p.debut) FROM postes p
                    WHERE p.employe_id = e.id AND (p.fin IS NULL OR p.fin >= CAST(SYSDATETIME() AS date))) AS postes,
                   (SELECT TOP (1) c.type FROM contrats c WHERE c.employe_id = e.id AND c.statut = 'EnCours') AS contrat
            FROM employes e
            WHERE e.tenant_id = @tenant AND (@actifsSeulement = 0 OR e.statut = 'Actif')
            ORDER BY e.nom, e.prenoms
            """,
            new { tenant = tenant.RequireTenantId(), actifsSeulement },
            cancellationToken);
        return lignes
            .Select(l => new EmployeDto(l.Id, l.Nom, l.Prenoms, l.Postes?.Split(',') ?? [], l.Contrat, l.DateEmbauche, l.Actif))
            .ToList();
    }

    public async Task<HeuresDuMoisDto?> HeuresAsync(Guid employe, int annee, int mois, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), employe, annee, mois };
        var feuille = await db.PremierAsync<LigneFeuille>(
            "SELECT id, statut, motif_rejet FROM feuilles_heures WHERE tenant_id = @tenant AND employe_id = @employe AND annee = @annee AND mois = @mois",
            parametres,
            cancellationToken);
        if (feuille is null)
        {
            return null;
        }

        var lignes = await db.ListeAsync<LigneHeuresDto>(
            "SELECT date, classe_id, minutes FROM lignes_heures WHERE feuille_d_heures_id = @id ORDER BY date",
            new { id = feuille.Id },
            cancellationToken);
        return new HeuresDuMoisDto(annee, mois, feuille.Statut, lignes.Sum(l => l.Minutes), lignes.ToList(), feuille.MotifRejet);
    }

    public async Task<IReadOnlyList<DossierEmployeDto>> DossiersAsync(CancellationToken cancellationToken)
    {
        var ecole = tenant.RequireTenantId();
        var aujourdhui = DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime);
        var employes = await db.Set<Employe>().AsNoTracking().Where(e => e.TenantId == ecole).ToListAsync(cancellationToken);
        var contrats = (await db.Set<Contrat>().AsNoTracking().Where(c => c.TenantId == ecole).ToListAsync(cancellationToken)).ToLookup(c => c.Employe);
        return employes
            .OrderBy(e => e.Nom, StringComparer.CurrentCulture)
            .ThenBy(e => e.Prenoms, StringComparer.CurrentCulture)
            .Select(e => new DossierEmployeDto(
                e.Id.Value,
                e.Nom,
                e.Prenoms,
                e.Postes.Where(p => p.Fin is null || p.Fin >= aujourdhui).OrderBy(p => p.Debut).Select(p => p.Type.VersDto().ToString()).ToList(),
                e.DateEmbauche,
                e.DateSortie,
                e.Statut == StatutEmploye.Actif,
                contrats[e.Id]
                    .OrderBy(c => c.Periode.Debut)
                    .Select(c => new ContratDto(c.Id.Value, c.Type.VersDto().ToString(), c.Salaire?.Montant.Amount, c.Taux?.Montant.Amount, c.Periode.Debut, c.Periode.Fin, c.Statut == StatutContrat.EnCours))
                    .ToList(),
                e.Utilisateur))
            .ToList();
    }

    public async Task<IReadOnlyList<CongeDto>> CongesAsync(CancellationToken cancellationToken)
    {
        var ecole = tenant.RequireTenantId();
        var conges = await db.Set<Conge>().AsNoTracking().Where(c => c.TenantId == ecole).ToListAsync(cancellationToken);
        return conges
            .OrderByDescending(c => c.Debut)
            .Select(c => new CongeDto(c.Id.Value, c.Employe.Value, c.Type.VersDto().ToString(), c.Debut, c.Fin, c.Statut.ToString()))
            .ToList();
    }

    public async Task<IReadOnlyList<PeriodePaieDto>> PeriodesPaieAsync(CancellationToken cancellationToken)
    {
        var ecole = tenant.RequireTenantId();
        var periodes = await db.Set<PeriodeDePaie>().AsNoTracking().Where(p => p.TenantId == ecole).ToListAsync(cancellationToken);
        return periodes
            .OrderByDescending(p => p.Mois.Annee)
            .ThenByDescending(p => p.Mois.Mois)
            .Select(p => new PeriodePaieDto(
                p.Id.Value,
                p.Mois.Annee,
                p.Mois.Mois,
                p.Statut.ToString(),
                p.Bulletins
                    .Select(b => new BulletinPaieDto(
                        b.Employe.Value,
                        b.SalaireBase.Amount,
                        b.Primes.Select(x => new ElementPaieDto(x.Libelle, x.Montant.Amount, x.Id.Value)).ToList(),
                        b.Retenues.Select(x => new ElementPaieDto(x.Libelle, x.Montant.Amount, x.Id.Value)).ToList(),
                        b.Avances.OrderBy(a => a.Versee).Select(a => new AvancePaieDto(a.Montant.Amount, a.Versee)).ToList(),
                        b.Net.Amount))
                    .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<FeuilleHeuresDto>> FeuillesHeuresAsync(CancellationToken cancellationToken)
    {
        var ecole = tenant.RequireTenantId();
        var feuilles = await db.Set<FeuilleDHeures>().AsNoTracking().Where(f => f.TenantId == ecole).ToListAsync(cancellationToken);
        return feuilles
            .OrderByDescending(f => f.Mois.Annee)
            .ThenByDescending(f => f.Mois.Mois)
            .Select(f => new FeuilleHeuresDto(
                f.Id.Value,
                f.Employe.Value,
                f.Mois.Annee,
                f.Mois.Mois,
                f.Statut.ToString(),
                f.MotifRejet,
                f.Lignes.OrderBy(l => l.Date).Select(l => new LigneFeuilleDto(l.Date, l.Classe, l.Duree.Minutes)).ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<AffectationDto>> AffectationsAsync(Guid? annee, CancellationToken cancellationToken) =>
        await db.ListeAsync<AffectationDto>(
            """
            SELECT id, enseignant_id AS employe_id, classe_id, matiere, annee_scolaire_id
            FROM affectations
            WHERE tenant_id = @tenant AND est_retiree = 0 AND (@annee IS NULL OR annee_scolaire_id = @annee)
            """,
            new { tenant = tenant.RequireTenantId(), annee },
            cancellationToken);

    private sealed record LigneEmploye(Guid Id, string Nom, string Prenoms, DateOnly DateEmbauche, bool Actif, string? Postes, string? Contrat);

    private sealed record LigneFeuille(Guid Id, string Statut, string? MotifRejet);
}
