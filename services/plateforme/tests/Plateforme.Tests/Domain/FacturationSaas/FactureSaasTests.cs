using BuildingBlocks.Domain;
using Plateforme.Domain.FacturationSaas;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.FacturationSaas;

public sealed class FactureSaasTests
{
    private static FactureSaas Emise()
    {
        var facture = FactureSaas.Creer(Ecoles.LesEtoiles, NumeroFacture.Generer(2026, 12));
        facture.AjouterLigne("Abonnement Essentiel 2026-2027", 300, Money.FromXof(3_000)).IsSuccess.ShouldBeTrue();
        facture.Emettre(new DateOnly(2026, 10, 15), Temps.Au(2026, 9, 15)).IsSuccess.ShouldBeTrue();
        facture.ClearDomainEvents();
        return facture;
    }

    [Fact]
    public void Le_numero_de_facture_suit_l_annee_et_la_sequence()
    {
        NumeroFacture.Generer(2026, 12).Valeur.ShouldBe("FAC-2026-00012");
    }

    [Fact]
    public void Emettre_une_facture_leve_FactureSaasEmise_avec_le_total()
    {
        var facture = FactureSaas.Creer(Ecoles.LesEtoiles, NumeroFacture.Generer(2026, 1));
        facture.AjouterLigne("Abonnement", 300, Money.FromXof(3_000)).IsSuccess.ShouldBeTrue();
        facture.AjouterLigne("Pack 1000 SMS", 1, Money.FromXof(20_000)).IsSuccess.ShouldBeTrue();

        facture.Emettre(new DateOnly(2026, 10, 15), Temps.Au(2026, 9, 15)).IsSuccess.ShouldBeTrue();

        facture.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<FactureSaasEmise>().Montant.ShouldBe(Money.FromXof(920_000));
    }

    [Fact]
    public void Emettre_une_facture_sans_ligne_echoue()
    {
        FactureSaas.Creer(Ecoles.LesEtoiles, NumeroFacture.Generer(2026, 1)).Emettre(new DateOnly(2026, 10, 15), Temps.Au(2026, 9, 15)).Error
            .ShouldBe(FacturationSaasErrors.FactureVide);
    }

    [Fact]
    public void Une_facture_emise_ne_recoit_plus_de_ligne()
    {
        Emise().AjouterLigne("Oubli", 1, Money.FromXof(1_000)).Error.ShouldBe(FacturationSaasErrors.FactureFigee);
    }

    [Fact]
    public void Deux_paiements_partiels_soldent_la_facture()
    {
        var facture = Emise();

        facture.EnregistrerPaiement(Money.FromXof(400_000), Temps.Au(2026, 9, 20)).IsSuccess.ShouldBeTrue();
        facture.Statut.ShouldBe(StatutFactureSaas.Emise);
        facture.EnregistrerPaiement(Money.FromXof(500_000), Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        facture.Statut.ShouldBe(StatutFactureSaas.Payee);
        facture.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<FactureSaasPayee>();
    }

    [Fact]
    public void Payer_plus_que_le_reste_du_echoue()
    {
        Emise().EnregistrerPaiement(Money.FromXof(900_001), Temps.Au(2026, 9, 20)).Error.ShouldBe(FacturationSaasErrors.MontantInvalide);
    }

    [Fact]
    public void Un_avoir_diminue_le_reste_du()
    {
        var facture = Emise();

        facture.AccorderAvoir(Money.FromXof(30_000), "10 élèves partis en octobre", Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        facture.ResteDu.ShouldBe(Money.FromXof(870_000));
    }

    [Fact]
    public void Marquer_en_retard_apres_l_echeance_leve_FactureSaasEnRetard()
    {
        var facture = Emise();

        facture.MarquerEnRetard(Temps.Au(2026, 10, 16)).IsSuccess.ShouldBeTrue();

        facture.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<FactureSaasEnRetard>().ResteDu.ShouldBe(Money.FromXof(900_000));
    }

    [Fact]
    public void Marquer_en_retard_avant_l_echeance_echoue()
    {
        Emise().MarquerEnRetard(Temps.Au(2026, 10, 15)).Error.ShouldBe(FacturationSaasErrors.PasEncoreEchue);
    }

    [Fact]
    public void Une_facture_en_retard_payee_en_totalite_passe_payee()
    {
        var facture = Emise();
        facture.MarquerEnRetard(Temps.Au(2026, 10, 16)).IsSuccess.ShouldBeTrue();

        facture.EnregistrerPaiement(Money.FromXof(900_000), Temps.Au(2026, 10, 20)).IsSuccess.ShouldBeTrue();

        facture.Statut.ShouldBe(StatutFactureSaas.Payee);
    }
}
