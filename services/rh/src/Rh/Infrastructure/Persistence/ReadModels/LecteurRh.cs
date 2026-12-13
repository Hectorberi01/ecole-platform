using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Rh.Application.Abstractions;
using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Infrastructure.Persistence.ReadModels;

/// <summary>Personnel et heures de l'école courante (SQL ; aucun montant salarial n'est lu ici).</summary>
internal sealed class LecteurRh(RhDbContext db, ITenantContext tenant) : ILecteurRh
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
            "SELECT id, statut FROM feuilles_heures WHERE tenant_id = @tenant AND employe_id = @employe AND annee = @annee AND mois = @mois",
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
        return new HeuresDuMoisDto(annee, mois, feuille.Statut, lignes.Sum(l => l.Minutes), lignes.ToList());
    }

    private sealed record LigneEmploye(Guid Id, string Nom, string Prenoms, DateOnly DateEmbauche, bool Actif, string? Postes, string? Contrat);

    private sealed record LigneFeuille(Guid Id, string Statut);
}
