using BuildingBlocks.Domain;
using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;
using Finance.Domain.Facturation;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Encaissement;

public sealed class PaiementTests
{
    private static readonly PosteCaisse Guichet = PosteCaisse.Depuis("c1").Value;
    private static readonly NumeroMobileMoney Payeur = NumeroMobileMoney.Depuis("01 97 00 00 01").Value;

    private static NumeroRecu Numero(int sequence) => NumeroRecu.Generer(Guichet, 2026, sequence);

    private static Paiement Especes(Echeancier echeancier, long montant) =>
        Paiement.EncaisserEspeces(Ecoles.LesEtoiles, echeancier.Eleve, echeancier.Id, Money.FromXof(montant), SessionDeCaisseId.Nouveau(), Numero(154), Temps.Au(2026, 9, 2)).Value;

    private static Paiement MobileMoneyInitie(Echeancier echeancier) =>
        Paiement.InitierMobileMoney(Ecoles.LesEtoiles, echeancier.Eleve, echeancier.Id, Money.FromXof(25_000), Operateur.Mtn, Payeur, Temps.Au(2026, 9, 2)).Value;

    [Fact]
    public void Le_numero_de_recu_suit_le_poste_l_annee_et_la_sequence()
    {
        Numero(154).Valeur.ShouldBe("REC-C1-2026-000154");
        NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 1).Valeur.ShouldBe("REC-MM-2026-000001");
    }

    [Theory]
    [InlineData("97000001", "+2290197000001")]
    [InlineData("+229 01 97 00 00 01", "+2290197000001")]
    public void Un_numero_mobile_money_beninois_est_normalise(string saisie, string attendu)
    {
        NumeroMobileMoney.Depuis(saisie).Value.Valeur.ShouldBe(attendu);
    }

    [Fact]
    public void Un_numero_etranger_est_refuse_pour_le_mobile_money()
    {
        NumeroMobileMoney.Depuis("+33612345678").Error.ShouldBe(EncaissementErrors.NumeroMobileMoneyInvalide);
    }

    [Fact]
    public void Un_encaissement_en_especes_emet_un_recu_et_leve_PaiementRecu()
    {
        var paiement = Especes(EcheancierBuilder.PourUnAine(), 25_000);

        paiement.Statut.ShouldBe(StatutPaiement.Confirme);
        paiement.Recu!.JetonVerification.Length.ShouldBe(32);
        var evenement = paiement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PaiementRecu>();
        evenement.NumeroRecu.ShouldBe("REC-C1-2026-000154");
        evenement.Mode.ShouldBe(ModePaiement.Especes);
    }

    [Fact]
    public void Un_paiement_nul_est_refuse()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        Paiement.EncaisserEspeces(Ecoles.LesEtoiles, echeancier.Eleve, echeancier.Id, Money.FromXof(0), SessionDeCaisseId.Nouveau(), Numero(1), Temps.Au(2026, 9, 2)).Error
            .ShouldBe(EncaissementErrors.MontantInvalide);
    }

    [Fact]
    public void Un_paiement_mobile_money_attend_le_webhook_pour_etre_confirme()
    {
        var paiement = MobileMoneyInitie(EcheancierBuilder.PourUnAine());

        paiement.Statut.ShouldBe(StatutPaiement.Initie);
        paiement.Recu.ShouldBeNull();
        paiement.ConfirmerMobileMoney(ReferenceOperateur.Depuis("MP241130.1324.A1B2").Value, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 1), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PaiementRecu>().ReferenceOperateur.ShouldBe("MP241130.1324.A1B2");
    }

    [Fact]
    public void Un_webhook_recu_deux_fois_ne_cree_qu_un_paiement()
    {
        var paiement = MobileMoneyInitie(EcheancierBuilder.PourUnAine());
        var reference = ReferenceOperateur.Depuis("MP241130.1324.A1B2").Value;
        paiement.ConfirmerMobileMoney(reference, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 1), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.ConfirmerMobileMoney(reference, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 2), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.Recu!.Numero.Valeur.ShouldBe("REC-MM-2026-000001");
        paiement.DomainEvents.Count.ShouldBe(1);
    }

    [Fact]
    public void Un_webhook_avec_une_autre_reference_est_refuse()
    {
        var paiement = MobileMoneyInitie(EcheancierBuilder.PourUnAine());
        paiement.ConfirmerMobileMoney(ReferenceOperateur.Depuis("REF-1").Value, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 1), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.ConfirmerMobileMoney(ReferenceOperateur.Depuis("REF-2").Value, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, 2), Temps.Au(2026, 9, 2)).Error
            .ShouldBe(EncaissementErrors.AutreReference);
    }

    [Fact]
    public void Un_paiement_mobile_money_refuse_par_l_operateur_echoue()
    {
        var paiement = MobileMoneyInitie(EcheancierBuilder.PourUnAine());

        paiement.Echouer("Solde insuffisant", Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PaiementEchoue>();
        paiement.ConfirmerMobileMoney(ReferenceOperateur.Depuis("REF-1").Value, Numero(2), Temps.Au(2026, 9, 2)).Error
            .ShouldBe(EncaissementErrors.TransitionInterdite(StatutPaiement.Echoue, StatutPaiement.Confirme));
    }

    [Fact]
    public void Le_paiement_est_impute_d_abord_sur_l_inscription_puis_par_date()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var paiement = Especes(echeancier, 60_000);

        ImputeurPaiement.Imputer(paiement, echeancier, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.Imputations.Select(i => i.Montant.Amount).ShouldBe([25_000, 35_000]);
        echeancier.FraisInscriptionSoldes.ShouldBeTrue();
        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(115_000));
    }

    [Fact]
    public void Un_paiement_superieur_au_du_est_refuse()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        ImputeurPaiement.Imputer(Especes(echeancier, 175_001), echeancier, Temps.Au(2026, 9, 2)).Error.ShouldBe(EncaissementErrors.SuperieurAuDu);
    }

    [Fact]
    public void Un_paiement_ne_s_impute_qu_une_fois()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var paiement = Especes(echeancier, 10_000);
        ImputeurPaiement.Imputer(paiement, echeancier, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        ImputeurPaiement.Imputer(paiement, echeancier, Temps.Au(2026, 9, 2)).Error.ShouldBe(EncaissementErrors.DejaImpute);
    }

    [Fact]
    public void Annuler_un_recu_le_garde_visible_et_rend_le_du()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var paiement = Especes(echeancier, 25_000);
        ImputeurPaiement.Imputer(paiement, echeancier, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        paiement.ClearDomainEvents();

        paiement.AnnulerRecu(MotifAnnulation.Depuis("Erreur de saisie du montant").Value, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        ImputeurPaiement.Desimputer(paiement, echeancier, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.Recu!.EstAnnule.ShouldBeTrue();
        paiement.Recu.Numero.Valeur.ShouldBe("REC-C1-2026-000154");
        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(175_000));
        paiement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<RecuAnnule>();
    }

    [Fact]
    public void Un_recu_ne_s_annule_qu_une_fois()
    {
        var paiement = Especes(EcheancierBuilder.PourUnAine(), 25_000);
        var motif = MotifAnnulation.Depuis("Erreur de saisie").Value;
        paiement.AnnulerRecu(motif, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        paiement.AnnulerRecu(motif, Temps.Au(2026, 9, 2)).Error.ShouldBe(EncaissementErrors.TransitionInterdite(StatutPaiement.Annule, StatutPaiement.Annule));
    }

    [Fact]
    public void Un_motif_d_annulation_trop_court_est_refuse()
    {
        MotifAnnulation.Depuis("oups").Error.ShouldBe(EncaissementErrors.MotifInvalide);
    }
}
