using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Finance.Application.Abstractions;
using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Caisse.Queries.SessionCourante;
using Finance.Application.Depenses.Queries.ListerDepenses;
using Finance.Application.Echanges;
using Finance.Application.Encaissement.Queries.ListerRecus;
using Finance.Application.Encaissement.Queries.VerifierRecu;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ListerEcheances;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;
using Finance.Application.Recouvrement.Queries.HistoriqueRelances;
using Finance.Application.Recouvrement.Queries.ListerRelances;
using Finance.Application.Tarification.Queries.ListerGrilles;
using Finance.Domain.Depenses;

namespace Finance.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures SQL de l'école courante ; la vérification de reçu passe par une policy RLS dédiée (jeton).</summary>
internal sealed class LecteurFinance(FinanceDbContext db, ITenantContext tenant) : ILecteurFinance
{
    public async Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), eleve };
        if (await db.PremierAsync<Guid?>("SELECT id FROM comptes_eleves WHERE tenant_id = @tenant AND eleve_id = @eleve", parametres, cancellationToken) is null)
        {
            return null;
        }

        var echeances = await db.ListeAsync<EcheanceDto>(
            """
            SELECT e.echeancier_id, e.libelle, e.montant, e.montant_paye AS paye, e.date_limite, e.statut
            FROM echeances e JOIN echeanciers ec ON ec.id = e.echeancier_id
            WHERE ec.tenant_id = @tenant AND ec.eleve_id = @eleve AND e.statut <> 'Annulee'
            ORDER BY e.date_limite, e.numero
            """,
            parametres,
            cancellationToken);
        var du = echeances.Sum(e => e.Montant);
        var paye = echeances.Sum(e => e.Paye);
        return new SoldeEleveDto(eleve, du, paye, du - paye, echeances.ToList());
    }

    public async Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), session };
        var entete = await db.PremierAsync<LigneSession>(
            "SELECT id, poste, statut, fond_initial, montant_compte, ecart FROM sessions_caisse WHERE tenant_id = @tenant AND id = @session",
            parametres,
            cancellationToken);
        if (entete is null)
        {
            return null;
        }

        var lignes = await db.ListeAsync<LigneJournalDto>(
            "SELECT numero_recu, montant, est_annule AS annule FROM encaissements_especes WHERE session_de_caisse_id = @session ORDER BY numero_recu",
            parametres,
            cancellationToken);
        return new JournalCaisseDto(
            entete.Id, entete.Poste, entete.Statut, entete.FondInitial, lignes.Where(l => !l.Annule).Sum(l => l.Montant), entete.MontantCompte, entete.Ecart, lignes.ToList());
    }

    public async Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken) =>
        await db.ListeAsync<ImpayeDto>(
            """
            SELECT cl.classe_id, cl.nom AS classe, ec.eleve_id, COALESCE(ce.nom_complet, ce.matricule, '') AS eleve,
                   CAST(SUM(e.montant - e.montant_paye) AS bigint) AS en_retard, MIN(e.date_limite) AS plus_ancienne_echeance
            FROM echeances e
            JOIN echeanciers ec ON ec.id = e.echeancier_id
            JOIN inscriptions_connues i ON i.inscription_id = ec.inscription_id
            JOIN classes_connues cl ON cl.classe_id = i.classe_id
            LEFT JOIN comptes_eleves ce ON ce.eleve_id = ec.eleve_id AND ce.tenant_id = ec.tenant_id
            WHERE ec.tenant_id = @tenant AND e.statut IN ('AVenir', 'EnRetard') AND e.date_limite < @aujourdhui
              AND (@classe IS NULL OR cl.classe_id = @classe)
            GROUP BY cl.classe_id, cl.nom, ec.eleve_id, ce.nom_complet, ce.matricule
            HAVING SUM(e.montant - e.montant_paye) > 0
            ORDER BY cl.nom, eleve
            """,
            new { tenant = tenant.RequireTenantId(), classe, aujourdhui },
            cancellationToken);

    // Sans école : SESSION_CONTEXT(N'verification_recu') ne rend visible que le reçu de ce jeton (et son paiement).
    public async Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken)
    {
        var ligne = await db.AvecContexteAsync(
            FinanceDbContext.CleVerificationRecu,
            jeton,
            () => db.PremierAsync<LigneRecu>(
                """
                SELECT r.numero, COALESCE(ec.nom, N'') AS ecole, p.montant, p.montant_devise AS devise, r.emis_le,
                       CAST(CASE WHEN r.annule_le IS NOT NULL THEN 1 ELSE 0 END AS bit) AS annule
                FROM recus r
                JOIN paiements p ON p.id = r.paiement_id
                LEFT JOIN ecoles_connues ec ON ec.ecole_id = p.tenant_id
                WHERE r.jeton_verification = @jeton
                """,
                new { jeton },
                cancellationToken),
            cancellationToken);
        return ligne is null ? null : new RecuVerifieDto(ligne.Numero, ligne.Ecole, ligne.Montant, ligne.Devise.Trim(), ligne.EmisLe, ligne.Annule);
    }

    public async Task<IReadOnlyList<GrilleDto>> GrillesAsync(Guid? annee, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), annee };
        var grilles = await db.ListeAsync<LigneGrille>(
            """
            SELECT id, annee_scolaire_id, niveau, CAST(CASE WHEN publiee_le IS NULL THEN 0 ELSE 1 END AS bit) AS publiee
            FROM grilles_tarifaires
            WHERE tenant_id = @tenant AND (@annee IS NULL OR annee_scolaire_id = @annee)
            ORDER BY niveau
            """,
            parametres,
            cancellationToken);
        var frais = (await db.ListeAsync<LigneFraisLue>(
                """
                SELECT l.grille_tarifaire_id, l.type, l.libelle, l.montant, l.nombre_echeances, l.obligatoire
                FROM lignes_frais l JOIN grilles_tarifaires g ON g.id = l.grille_tarifaire_id
                WHERE g.tenant_id = @tenant AND (@annee IS NULL OR g.annee_scolaire_id = @annee)
                ORDER BY CASE l.type WHEN 'Inscription' THEN 0 WHEN 'Scolarite' THEN 1 ELSE 2 END, l.libelle
                """,
                parametres,
                cancellationToken))
            .ToLookup(l => l.GrilleTarifaireId);
        var reductions = (await db.ListeAsync<ReductionLue>(
                """
                SELECT r.grille_tarifaire_id, r.type, r.taux
                FROM regles_reduction r JOIN grilles_tarifaires g ON g.id = r.grille_tarifaire_id
                WHERE g.tenant_id = @tenant AND (@annee IS NULL OR g.annee_scolaire_id = @annee)
                """,
                parametres,
                cancellationToken))
            .ToLookup(r => r.GrilleTarifaireId);
        return grilles
            .Select(g => new GrilleDto(
                g.Id,
                g.AnneeScolaireId,
                g.Niveau,
                g.Publiee,
                frais[g.Id].Select(l => new LigneGrilleDto(l.Type, l.Libelle, l.Montant, l.NombreEcheances, l.Obligatoire)).ToList(),
                reductions[g.Id].Select(r => new ReductionGrilleDto(r.Type, r.Taux)).ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<EcheanceEleveDto>> EcheancesAsync(CancellationToken cancellationToken) =>
        await db.ListeAsync<EcheanceEleveDto>(
            """
            SELECT ec.eleve_id, e.echeancier_id, e.type, e.libelle, e.montant, e.montant_paye AS paye, e.date_limite, e.statut
            FROM echeances e JOIN echeanciers ec ON ec.id = e.echeancier_id
            WHERE ec.tenant_id = @tenant AND e.statut <> 'Annulee'
            ORDER BY ec.eleve_id, e.date_limite, e.numero
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);

    // Reste recalculé à la lecture : un paiement du jour fait sortir l'élève de la liste avant la clôture du lendemain.
    public async Task<IReadOnlyList<RelanceDto>> RelancesAsync(CancellationToken cancellationToken) =>
        await db.ListeAsync<RelanceDto>(
            """
            SELECT d.id AS dossier_id, d.eleve_id, COALESCE(ce.nom_complet, ce.matricule, N'') AS eleve, cl.nom AS classe,
                   d.palier, d.ouvert_le, COALESCE(r.depuis, d.en_retard_depuis) AS en_retard_depuis, CAST(r.reste AS bigint) AS reste,
                   d.promesse_jusquau, a.type AS derniere_action, a.le AS derniere_action_le, a.resultat AS dernier_resultat,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM actions_relance x WHERE x.dossier_id = d.id AND x.type = 'Courrier') THEN 1 ELSE 0 END AS bit) AS courrier_remis
            FROM dossiers_relance d
            CROSS APPLY (SELECT SUM(e.montant - e.montant_paye) AS reste, MIN(e.date_limite) AS depuis
                         FROM echeances e WHERE e.echeancier_id = d.echeancier_id AND e.statut = 'EnRetard') r
            OUTER APPLY (SELECT TOP 1 x.type, x.le, x.resultat FROM actions_relance x WHERE x.dossier_id = d.id ORDER BY x.le DESC) a
            LEFT JOIN echeanciers ec ON ec.id = d.echeancier_id
            LEFT JOIN inscriptions_connues i ON i.inscription_id = ec.inscription_id
            LEFT JOIN classes_connues cl ON cl.classe_id = i.classe_id
            LEFT JOIN comptes_eleves ce ON ce.eleve_id = d.eleve_id AND ce.tenant_id = d.tenant_id
            WHERE d.tenant_id = @tenant AND d.clos_le IS NULL AND r.reste > 0
            ORDER BY CASE d.palier WHEN 'MiseEnDemeure' THEN 4 WHEN 'Appel' THEN 3 WHEN 'Relance' THEN 2 ELSE 1 END DESC, en_retard_depuis
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);

    public async Task<IReadOnlyList<ActionRelanceDto>> HistoriqueRelancesAsync(Guid eleve, CancellationToken cancellationToken) =>
        await db.ListeAsync<ActionRelanceDto>(
            """
            SELECT a.dossier_id, a.le, a.type, a.palier, a.resultat, a.note, a.promesse,
                   CAST(CASE WHEN d.clos_le IS NULL THEN 0 ELSE 1 END AS bit) AS dossier_clos
            FROM actions_relance a JOIN dossiers_relance d ON d.id = a.dossier_id
            WHERE d.tenant_id = @tenant AND d.eleve_id = @eleve
            ORDER BY a.le DESC
            """,
            new { tenant = tenant.RequireTenantId(), eleve },
            cancellationToken);

    public async Task<IReadOnlyList<RecuDto>> RecusAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), depuis = depuis is { } d ? new DateTimeOffset(d.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) : (DateTimeOffset?)null, eleve };
        var recus = await db.ListeAsync<LigneRecuListe>(
            """
            SELECT p.id AS paiement_id, r.numero, r.emis_le, p.eleve_id, p.montant, p.mode, p.operateur, s.poste,
                   CASE WHEN r.annule_le IS NOT NULL THEN COALESCE(r.motif_annulation, N'Annulé') END AS motif_annulation
            FROM recus r
            JOIN paiements p ON p.id = r.paiement_id
            LEFT JOIN sessions_caisse s ON s.id = p.session_id
            WHERE r.tenant_id = @tenant AND (@depuis IS NULL OR r.emis_le >= @depuis) AND (@eleve IS NULL OR p.eleve_id = @eleve)
            ORDER BY r.emis_le DESC, r.numero DESC
            """,
            parametres,
            cancellationToken);
        var imputations = (await db.ListeAsync<ImputationLue>(
                """
                SELECT i.paiement_id, e.libelle AS echeance, i.montant
                FROM imputations i
                JOIN echeances e ON e.id = i.echeance_id
                JOIN recus r ON r.paiement_id = i.paiement_id
                JOIN paiements p ON p.id = i.paiement_id
                WHERE r.tenant_id = @tenant AND (@depuis IS NULL OR r.emis_le >= @depuis) AND (@eleve IS NULL OR p.eleve_id = @eleve)
                ORDER BY e.date_limite, e.numero
                """,
                parametres,
                cancellationToken))
            .ToLookup(i => i.PaiementId);
        return recus
            .Select(r => new RecuDto(
                r.Numero, r.EmisLe, r.EleveId, r.Montant, r.Mode, r.Operateur, r.Poste, r.MotifAnnulation,
                imputations[r.PaiementId].Select(i => new ImputationRecuDto(i.Echeance, i.Montant)).ToList()))
            .ToList();
    }

    public async Task<SessionCaisseDto?> SessionOuverteAsync(Guid caissier, CancellationToken cancellationToken) =>
        await db.PremierAsync<SessionCaisseDto>(
            """
            SELECT TOP 1 s.id, s.poste, s.fond_initial, s.ouverte_le,
                   CAST(COALESCE((SELECT SUM(x.montant) FROM encaissements_especes x WHERE x.session_de_caisse_id = s.id AND x.est_annule = 0), 0) AS bigint) AS encaisse
            FROM sessions_caisse s
            WHERE s.tenant_id = @tenant AND s.caissier_id = @caissier AND s.statut = 'Ouverte'
            ORDER BY s.ouverte_le DESC
            """,
            new { tenant = tenant.RequireTenantId(), caissier },
            cancellationToken);

    public async Task<IReadOnlyList<DepenseDto>> DepensesAsync(CancellationToken cancellationToken)
    {
        var depenses = await db.ListeAsync<DepenseDto>(
            """
            SELECT id, date, categorie, libelle, montant, justificatif, fournisseur_id
            FROM depenses
            WHERE tenant_id = @tenant
            ORDER BY date DESC, libelle
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);
        return depenses.Select(d => d with { Categorie = Enum.Parse<CategorieDepense>(d.Categorie).VersDto().ToString() }).ToList();
    }

    private sealed record LigneSession(Guid Id, string Poste, string Statut, long FondInitial, long? MontantCompte, long? Ecart);

    private sealed record LigneRecu(string Numero, string Ecole, long Montant, string Devise, DateTimeOffset EmisLe, bool Annule);

    private sealed record LigneGrille(Guid Id, Guid AnneeScolaireId, string Niveau, bool Publiee);

    private sealed record LigneFraisLue(Guid GrilleTarifaireId, string Type, string Libelle, long Montant, int NombreEcheances, bool Obligatoire);

    private sealed record ReductionLue(Guid GrilleTarifaireId, string Type, decimal Taux);

    private sealed record LigneRecuListe(Guid PaiementId, string Numero, DateTimeOffset EmisLe, Guid EleveId, long Montant, string Mode, string? Operateur, string? Poste, string? MotifAnnulation);

    private sealed record ImputationLue(Guid PaiementId, string Echeance, long Montant);
}
