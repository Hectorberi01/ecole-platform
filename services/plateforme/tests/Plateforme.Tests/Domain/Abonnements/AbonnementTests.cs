using BuildingBlocks.Domain;
using Plateforme.Domain.Abonnements;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.Abonnements;

public sealed class AbonnementTests
{
    private static readonly PeriodeAbonnement AnneeScolaire = PeriodeAbonnement.UnAn(new DateOnly(2026, 9, 1));

    private static Offre Essentiel() =>
        Offre.Creer("Essentiel", PrixParEleve.Depuis(Money.FromXof(3_000)).Value, QuotaSmsInclus.Depuis(500).Value).Value;

    private static Abonnement Souscrit(Offre offre)
    {
        var abonnement = Abonnement.Souscrire(Ecoles.LesEtoiles, offre, AnneeScolaire, Temps.Au(2026, 9, 1)).Value;
        abonnement.ClearDomainEvents();
        return abonnement;
    }

    [Fact]
    public void Souscrire_fige_le_prix_et_leve_AbonnementActive()
    {
        var abonnement = Abonnement.Souscrire(Ecoles.LesEtoiles, Essentiel(), AnneeScolaire, Temps.Au(2026, 9, 1)).Value;

        abonnement.MontantPour(312).ShouldBe(Money.FromXof(936_000));
        var evenement = abonnement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AbonnementActive>();
        evenement.QuotaSmsMensuel.ShouldBe(500);
        evenement.Fin.ShouldBe(new DateOnly(2027, 8, 31));
    }

    [Fact]
    public void Souscrire_une_offre_retiree_echoue()
    {
        var offre = Essentiel();
        offre.Retirer();

        Abonnement.Souscrire(Ecoles.LesEtoiles, offre, AnneeScolaire, Temps.Au(2026, 9, 1)).Error.ShouldBe(AbonnementsErrors.OffreRetiree);
    }

    [Fact]
    public void Un_prix_nul_ou_dans_une_autre_devise_est_refuse()
    {
        PrixParEleve.Depuis(Money.FromXof(0)).Error.ShouldBe(AbonnementsErrors.PrixInvalide);
        PrixParEleve.Depuis(new Money(5, "EUR")).Error.ShouldBe(AbonnementsErrors.PrixInvalide);
    }

    [Fact]
    public void Une_periode_de_plus_d_un_an_est_refusee()
    {
        PeriodeAbonnement.Depuis(new DateOnly(2026, 9, 1), new DateOnly(2027, 9, 1)).Error.ShouldBe(AbonnementsErrors.PeriodeInvalide);
    }

    [Fact]
    public void Renouveler_passe_a_la_periode_suivante_au_prix_actuel_de_l_offre()
    {
        var offre = Essentiel();
        var abonnement = Souscrit(offre);
        offre.ChangerPrix(PrixParEleve.Depuis(Money.FromXof(3_500)).Value);

        abonnement.Renouveler(offre, Temps.Au(2027, 8, 25)).IsSuccess.ShouldBeTrue();

        abonnement.Periode.Debut.ShouldBe(new DateOnly(2027, 9, 1));
        abonnement.MontantPour(1).ShouldBe(Money.FromXof(3_500));
        abonnement.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AbonnementRenouvele>();
    }

    [Fact]
    public void Renouveler_un_abonnement_suspendu_echoue()
    {
        var offre = Essentiel();
        var abonnement = Souscrit(offre);
        abonnement.Suspendre(Temps.Au(2026, 11, 1)).IsSuccess.ShouldBeTrue();

        abonnement.Renouveler(offre, Temps.Au(2027, 8, 25)).Error
            .ShouldBe(AbonnementsErrors.TransitionInterdite(StatutAbonnement.Suspendu, StatutAbonnement.Actif));
    }

    [Fact]
    public void Suspendre_puis_reactiver_leve_AbonnementSuspendu_puis_AbonnementActive()
    {
        var abonnement = Souscrit(Essentiel());

        abonnement.Suspendre(Temps.Au(2026, 11, 1)).IsSuccess.ShouldBeTrue();
        abonnement.Reactiver(Temps.Au(2026, 11, 5)).IsSuccess.ShouldBeTrue();

        abonnement.DomainEvents.Select(e => e.GetType()).ShouldBe([typeof(AbonnementSuspendu), typeof(AbonnementActive)]);
    }

    [Fact]
    public void Un_abonnement_resilie_ne_se_reactive_pas()
    {
        var abonnement = Souscrit(Essentiel());
        abonnement.Resilier().IsSuccess.ShouldBeTrue();

        abonnement.Reactiver(Temps.Au(2026, 11, 5)).Error.ShouldBe(AbonnementsErrors.TransitionInterdite(StatutAbonnement.Resilie, StatutAbonnement.Actif));
    }

    [Fact]
    public void Une_periode_n_est_facturee_qu_une_fois()
    {
        var offre = Essentiel();
        var abonnement = Souscrit(offre);

        abonnement.AFacturer(new DateOnly(2026, 8, 31)).ShouldBeFalse();
        abonnement.MarquerFacture(new DateOnly(2026, 10, 31)).IsSuccess.ShouldBeTrue();
        abonnement.MarquerFacture(new DateOnly(2026, 11, 30)).Error.ShouldBe(AbonnementsErrors.DejaFacture);

        abonnement.Renouveler(offre, Temps.Au(2027, 9, 1));
        abonnement.AFacturer(new DateOnly(2027, 10, 31)).ShouldBeTrue();
    }
}
