using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Finance.Application;
using Finance.Application.Caisse.Commands.OuvrirCaisse;
using Finance.Application.Echanges;
using Finance.Application.Encaissement.Commands.AnnulerRecu;
using Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;
using Finance.Application.Encaissement.Commands.EncaisserEspeces;
using Finance.Application.Encaissement.Commands.ExpirerPaiementsMobileMoney;
using Finance.Application.Encaissement.Commands.InitierPaiementMobileMoney;
using Finance.Application.Encaissement.Commands.RapprocherMobileMoney;
using Finance.Application.Encaissement.Commands.ReglerMoyensPaiement;
using Finance.Application.Encaissement.Queries.MoyensPaiement;
using Finance.Application.Encaissement.Queries.ObtenirPaiement;
using Finance.Application.Facturation.Commands.AccorderReduction;
using Finance.Domain.Encaissement;
using Finance.Tests.Application.Fakes;
using V1 = Finance.Contracts.V1;
using static Finance.Tests.Application.Fakes.FinanceDeTest;

namespace Finance.Tests.Application;

public sealed class EncaissementTests : IDisposable
{
    private static readonly Guid Eleve = Guid.CreateVersion7();
    private static readonly Guid Inscription = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task L_inscription_demandee_cree_l_echeancier_une_seule_fois()
    {
        await _app.PublierGrille();

        await Recevoir(new Scolarite.Contracts.V1.InscriptionDemandee(Inscription, Eleve, Guid.CreateVersion7(), Annee, "Nouvelle", Maintenant));
        await Recevoir(new Scolarite.Contracts.V1.InscriptionDemandee(Inscription, Eleve, Guid.CreateVersion7(), Annee, "Nouvelle", Maintenant));

        var cree = _app.Publicateur.De<V1.EcheancierCree>().ShouldHaveSingleItem();
        cree.Total.ShouldBe(175_000);
        cree.NombreEcheances.ShouldBe(4);
    }

    [Fact]
    public async Task Les_especes_soldent_l_inscription_et_une_saisie_rejouee_ne_compte_qu_une_fois()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Caissier);
        (await _app.Envoyer(new OuvrirCaisseCommand("C1", 10_000))).IsSuccess.ShouldBeTrue();
        var saisie = new EncaisserEspecesCommand(Guid.CreateVersion7(), Maintenant, echeancier, 25_000);

        var recu = await _app.Envoyer(saisie);
        (await _app.Envoyer(saisie)).Value.ShouldBe(recu.Value);

        recu.Value.NumeroRecu.ShouldBe("REC-C1-2026-000001");
        _app.Service<PaiementsEnMemoire>().Tous.ShouldHaveSingleItem();
        _app.Publicateur.De<V1.FraisInscriptionPayes>().ShouldHaveSingleItem().InscriptionId.ShouldBe(Inscription);
        _app.Publicateur.De<V1.PaiementRecu>().ShouldHaveSingleItem().Mode.ShouldBe("Especes");
    }

    [Fact]
    public async Task Sans_caisse_ouverte_on_n_encaisse_pas()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Caissier);

        (await _app.Envoyer(new EncaisserEspecesCommand(Guid.CreateVersion7(), Maintenant, echeancier, 25_000))).Error.ShouldBe(FinanceErrors.CaisseFermee);
    }

    [Fact]
    public async Task L_ecole_ferme_un_operateur_et_fait_payer_les_frais_au_parent()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        var reglage = new ReglerMoyensPaiementCommand([
            new MoyenPaiementDto(OperateurDto.Moov, false, true, 0, false),
            new MoyenPaiementDto(OperateurDto.Mtn, true, true, 1.5m, true),
        ]);
        (await _app.Envoyer(reglage)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(reglage)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new ReglerMoyensPaiementCommand([new MoyenPaiementDto(OperateurDto.Celtiis, true, true, 12, true)]))).Error.ShouldBe(EncaissementErrors.TauxFraisInvalide);
        var lus = (await _app.Envoyer(new MoyensPaiementQuery())).Value;
        lus.Select(m => (m.Operateur, m.OuvertParents, m.TauxFrais)).ShouldBe([(OperateurDto.Mtn, true, 1.5m), (OperateurDto.Moov, false, 0m), (OperateurDto.Celtiis, true, 0m)]);

        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Moov, "0196000001"))).Error.ShouldBe(EncaissementErrors.MoyenFerme);
        var id = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Value;

        // 1,5 % de 25 000 = 375 FCFA, ajoutés au débit ; le paiement (et le reçu) garde 25 000.
        _app.Service<PasserelleDeTest>().Montants.Last().ShouldBe(Money.FromXof(25_375));
        var paiement = _app.Service<PaiementsEnMemoire>().Tous.Single(p => p.Id.Value == id);
        (paiement.Montant, paiement.FraisPayeur).ShouldBe((Money.FromXof(25_000), Money.FromXof(375)));
    }

    [Fact]
    public async Task Au_guichet_le_mobile_money_suit_le_reglage_caisse_et_se_rattache_a_la_session()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        await _app.Envoyer(new ReglerMoyensPaiementCommand([
            new MoyenPaiementDto(OperateurDto.Moov, true, false, 0, false),
            new MoyenPaiementDto(OperateurDto.Mtn, false, true, 0, false),
        ]));
        _app.Utilisateur.Devient(Ecole, Roles.Caissier);
        _app.Utilisateur.ElevesAccessibles = []; // Jeton du personnel : aucun élève propre.

        (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Error.ShouldBe(FinanceErrors.CaisseFermee);
        await _app.Envoyer(new OuvrirCaisseCommand("C1", 0));
        (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Moov, "0196000001"))).Error.ShouldBe(EncaissementErrors.MoyenFerme);

        // MTN : fermé aux parents, ouvert au guichet.
        var id = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Value;
        _app.Service<PaiementsEnMemoire>().Tous.Single(p => p.Id.Value == id).Session.ShouldNotBeNull();
        (await _app.Envoyer(new ObtenirPaiementQuery(id))).Value.Statut.ShouldBe("Initie");
    }

    [Fact]
    public async Task Un_compte_caissier_et_parent_paie_comme_parent_caisse_fermee()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Caissier, Roles.Parent);
        _app.Utilisateur.ElevesAccessibles = [Guid.CreateVersion7()];

        // Caisse fermée : portée parent, l'échéancier d'un autre enfant est refusé.
        (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Error.ShouldBe(FinanceErrors.EcheancierIntrouvable);
        await _app.Envoyer(new OuvrirCaisseCommand("C1", 0));
        var id = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Value;
        _app.Service<PaiementsEnMemoire>().Tous.Single(p => p.Id.Value == id).Session.ShouldNotBeNull();
    }

    [Fact]
    public async Task Un_parent_ne_paie_pas_l_echeancier_d_un_autre_enfant()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        _app.Utilisateur.ElevesAccessibles = [Guid.CreateVersion7()];

        (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Error.ShouldBe(FinanceErrors.EcheancierIntrouvable);
    }

    [Fact]
    public async Task Le_webhook_mobile_money_rejoue_ne_confirme_qu_une_fois_et_le_rapprochement_rattrape_un_webhook_perdu()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var premier = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Value;
        var second = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 50_000, OperateurDto.Moov, "0196000001"))).Value;

        _app.Utilisateur.Devient(null);
        (await _app.Envoyer(new ConfirmerPaiementMobileMoneyCommand(premier, true, "MTN-778899"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new ConfirmerPaiementMobileMoneyCommand(premier, true, "MTN-778899"))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.PaiementRecu>().ShouldHaveSingleItem().NumeroRecu.ShouldStartWith("REC-MM-2026-");

        _app.Service<PasserelleDeTest>().Releve.AddRange([new(premier, "MTN-778899", 25_000), new(second, "MOOV-1234", 50_000), new(Guid.CreateVersion7(), "MTN-0000", 1_000)]);
        _app.Utilisateur.Devient(Ecole, Roles.Comptable);
        var rapprochement = (await _app.Envoyer(new RapprocherMobileMoneyCommand(new DateOnly(2026, 9, 10)))).Value;

        (rapprochement.Concordants, rapprochement.Confirmes).ShouldBe((1, 1));
        rapprochement.Inconnus.ShouldBe(["MTN-0000"]);
        _app.Publicateur.De<V1.PaiementRecu>().Count().ShouldBe(2);
    }

    [Fact]
    public async Task Un_paiement_mobile_money_jamais_confirme_expire_et_seulement_lui()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var ancien = (await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 25_000, OperateurDto.Mtn, "0197000001"))).Value;
        _app.Horloge.Advance(TimeSpan.FromDays(3));
        await _app.Envoyer(new InitierPaiementMobileMoneyCommand(echeancier, 10_000, OperateurDto.Mtn, "0197000001"));

        _app.Utilisateur.DevientSysteme(Ecole);
        (await _app.Envoyer(new ExpirerPaiementsMobileMoneyCommand(_app.Horloge.GetUtcNow().AddDays(-2)))).Value.ShouldBe(1);

        _app.Service<PaiementsEnMemoire>().Tous.Single(p => p.Id.Value == ancien).Statut.ShouldBe(StatutPaiement.Echoue);
        _app.Service<PaiementsEnMemoire>().Tous.Count(p => p.Statut == StatutPaiement.Initie).ShouldBe(1);
    }

    [Fact]
    public async Task Une_reduction_apres_coup_et_l_annulation_d_un_recu_recalculent_le_du()
    {
        var echeancier = await Echeancier();
        _app.Utilisateur.Devient(Ecole, Roles.Caissier);
        await _app.Envoyer(new OuvrirCaisseCommand("C1", 0));
        var recu = (await _app.Envoyer(new EncaisserEspecesCommand(Guid.CreateVersion7(), Maintenant, echeancier, 75_000))).Value;

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new AccorderReductionCommand(echeancier, TypeFraisDto.Scolarite, 30_000, "Bourse communale"))).IsSuccess.ShouldBeTrue();
        Du().ShouldBe(70_000);

        (await _app.Envoyer(new AnnulerRecuCommand(recu.NumeroRecu, "Erreur de saisie du montant"))).IsSuccess.ShouldBeTrue();
        Du().ShouldBe(145_000);
        _app.Publicateur.De<V1.RecuAnnule>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Le_transfert_annule_les_echeances_futures_et_la_paie_devient_une_depense()
    {
        await Echeancier();

        await Recevoir(new Scolarite.Contracts.V1.EleveTransfere(Guid.CreateVersion7(), Guid.CreateVersion7(), Ecole, Eleve, new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero)));
        await Recevoir(new Rh.Contracts.V1.PaieValidee(Guid.CreateVersion7(), 2026, 8, 2_400_000, "XOF", 18, Maintenant));

        _app.Publicateur.De<V1.EcheancesAnnulees>().ShouldHaveSingleItem().Nombre.ShouldBe(2);
        var depense = _app.Publicateur.De<V1.DepenseEnregistree>().ShouldHaveSingleItem();
        depense.Categorie.ShouldBe("Salaires");
        depense.Date.ShouldBe(new DateOnly(2026, 9, 10));
    }

    private long Du() => _app.Service<EcheanciersEnMemoire>().Tous.Single().TotalDu.Montant.Amount;

    private async Task<Guid> Echeancier()
    {
        await _app.PublierGrille();
        await Recevoir(new Scolarite.Contracts.V1.InscriptionDemandee(Inscription, Eleve, Guid.CreateVersion7(), Annee, "Nouvelle", Maintenant));
        return _app.Service<EcheanciersEnMemoire>().Tous.Single().Id.Value;
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
