using BuildingBlocks.Domain;
using Finance.Domain.Encaissement;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Facturation;

public sealed class EcheancierTests
{
    [Fact]
    public void Generer_un_echeancier_decoupe_les_frais_en_tranches_et_leve_EcheancierCree()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine);

        var echeancier = Echeancier.Generer(Ecoles.LesEtoiles, EcheancierBuilder.Eleve, GrilleBuilder.Annee, EcheancierBuilder.Inscription, frais, GrilleBuilder.DatesTranches, Temps.Au(2026, 9, 1)).Value;

        echeancier.Echeances.Select(e => e.Libelle).ShouldBe(["Frais d'inscription", "Scolarité (1/3)", "Scolarité (2/3)", "Scolarité (3/3)"]);
        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(175_000));
        echeancier.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EcheancierCree>().NombreEcheances.ShouldBe(4);
    }

    [Fact]
    public void Le_reste_de_la_division_va_a_la_premiere_tranche()
    {
        var frais = new[] { new FraisNet(TypeFrais.Scolarite, "Scolarité", Money.FromXof(100_000), Money.FromXof(100_000), 3, null) };

        var echeancier = Echeancier.Generer(Ecoles.LesEtoiles, EcheancierBuilder.Eleve, GrilleBuilder.Annee, EcheancierBuilder.Inscription, frais, GrilleBuilder.DatesTranches, Temps.Au(2026, 9, 1)).Value;

        echeancier.Echeances.Select(e => e.Montant.Amount).ShouldBe([33_334, 33_333, 33_333]);
    }

    [Fact]
    public void Generer_avec_moins_de_dates_que_de_tranches_echoue()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine);

        Echeancier.Generer(Ecoles.LesEtoiles, EcheancierBuilder.Eleve, GrilleBuilder.Annee, EcheancierBuilder.Inscription, frais, GrilleBuilder.DatesTranches[..2], Temps.Au(2026, 9, 1)).Error
            .ShouldBe(FacturationErrors.DatesInsuffisantes);
    }

    [Fact]
    public void Generer_sans_frais_a_payer_echoue()
    {
        Echeancier.Generer(Ecoles.LesEtoiles, EcheancierBuilder.Eleve, GrilleBuilder.Annee, EcheancierBuilder.Inscription, [], GrilleBuilder.DatesTranches, Temps.Au(2026, 9, 1)).Error
            .ShouldBe(FacturationErrors.AucunFrais);
    }

    [Fact]
    public void Solder_l_inscription_leve_FraisInscriptionPayes()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var inscription = echeancier.Echeances.First();

        echeancier.Imputer(inscription.Id, Money.FromXof(10_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        echeancier.DomainEvents.ShouldBeEmpty();
        echeancier.Imputer(inscription.Id, Money.FromXof(15_000), Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();

        echeancier.FraisInscriptionSoldes.ShouldBeTrue();
        echeancier.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<FraisInscriptionPayes>().InscriptionId.ShouldBe(EcheancierBuilder.Inscription);
    }

    [Fact]
    public void Imputer_plus_que_le_reste_d_une_echeance_echoue()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        echeancier.Imputer(echeancier.Echeances.First().Id, Money.FromXof(25_001), Temps.Au(2026, 9, 2)).Error.ShouldBe(FacturationErrors.ImputationInvalide);
    }

    [Fact]
    public void Une_echeance_depassee_passe_en_retard_une_seule_fois()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        echeancier.MarquerLesRetards(Temps.Au(2026, 10, 1)).ShouldBe(2);
        echeancier.MarquerLesRetards(Temps.Au(2026, 10, 2)).ShouldBe(0);

        echeancier.DomainEvents.OfType<EcheanceEnRetard>().Count().ShouldBe(2);
    }

    [Fact]
    public void Une_echeance_soldee_ne_passe_pas_en_retard()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        echeancier.Imputer(echeancier.Echeances.First().Id, Money.FromXof(25_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        echeancier.MarquerLesRetards(Temps.Au(2026, 10, 1)).ShouldBe(1);
    }

    [Fact]
    public void Au_transfert_les_echeances_futures_sont_annulees_et_le_du_conserve()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var deuxieme = echeancier.Echeances.Single(e => e.Libelle == "Scolarité (2/3)");
        echeancier.Imputer(deuxieme.Id, Money.FromXof(20_000), Temps.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();

        echeancier.AnnulerEcheancesFutures(new DateOnly(2026, 12, 20), Temps.Au(2026, 12, 20)).IsSuccess.ShouldBeTrue();

        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(75_000));
        deuxieme.Montant.ShouldBe(Money.FromXof(20_000));
        echeancier.DomainEvents.OfType<EcheancesAnnulees>().ShouldHaveSingleItem().MontantAnnule.ShouldBe(Money.FromXof(80_000));
    }

    [Fact]
    public void Retirer_une_imputation_rouvre_l_echeance_en_retard_si_elle_est_depassee()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var inscription = echeancier.Echeances.First();
        echeancier.Imputer(inscription.Id, Money.FromXof(25_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        echeancier.RetirerImputation(inscription.Id, Money.FromXof(25_000), Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        inscription.Statut.ShouldBe(StatutEcheance.EnRetard);
        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(175_000));
    }
}
