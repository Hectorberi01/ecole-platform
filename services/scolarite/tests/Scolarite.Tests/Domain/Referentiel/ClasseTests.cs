using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Referentiel;

public sealed class ClasseTests
{
    private static readonly NomClasse TleD = NomClasse.Depuis("Tle D").Value;

    [Fact]
    public void Creer_une_classe_de_terminale_D_leve_ClasseCreee()
    {
        var annee = new AnneeScolaireBuilder().Construire();

        var classe = Classe.Creer(Ecoles.LesEtoiles, annee.Id, Niveau.Terminale, Serie.D, TleD, Capacite.Depuis(45).Value, Temps.Au(2026, 9, 1)).Value;

        classe.EstOuverte.ShouldBeTrue();
        var evenement = classe.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ClasseCreee>();
        evenement.Serie.ShouldBe(Serie.D);
        evenement.Nom.ShouldBe("Tle D");
        evenement.Capacite.ShouldBe(45);
    }

    [Fact]
    public void Creer_une_classe_du_second_cycle_sans_serie_echoue()
    {
        Classe.Creer(Ecoles.LesEtoiles, AnneeScolaireId.Nouveau(), Niveau.Seconde, null, TleD, Capacite.Depuis(45).Value, Temps.Au(2026, 9, 1)).Error
            .ShouldBe(ClasseErrors.SerieObligatoire);
    }

    [Fact]
    public void Creer_une_classe_de_CM2_avec_une_serie_echoue()
    {
        Classe.Creer(Ecoles.LesEtoiles, AnneeScolaireId.Nouveau(), Niveau.CM2, Serie.C, TleD, Capacite.Depuis(45).Value, Temps.Au(2026, 9, 1)).Error
            .ShouldBe(ClasseErrors.SerieInterdite);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Une classe au nom beaucoup trop long")]
    public void Un_nom_de_classe_vide_ou_trop_long_est_refuse(string nom)
    {
        NomClasse.Depuis(nom).IsFailure.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(151)]
    public void Une_capacite_hors_de_1_a_150_est_refusee(int capacite)
    {
        Capacite.Depuis(capacite).Error.ShouldBe(ClasseErrors.CapaciteInvalide);
    }

    [Fact]
    public void Les_places_disponibles_ne_sont_jamais_negatives()
    {
        var classe = new ClasseBuilder().AvecCapacite(30).Construire();

        classe.PlacesDisponibles(28).ShouldBe(2);
        classe.PlacesDisponibles(35).ShouldBe(0);
    }

    [Fact]
    public void Reduire_la_capacite_sous_l_effectif_echoue()
    {
        var classe = new ClasseBuilder().AvecCapacite(40).Construire();

        classe.ModifierCapacite(Capacite.Depuis(30).Value, 35, Temps.Au(2026, 10, 1)).Error.ShouldBe(ClasseErrors.CapaciteInferieureAEffectif);
    }

    [Fact]
    public void Augmenter_la_capacite_leve_CapaciteClasseModifiee()
    {
        var classe = new ClasseBuilder().AvecCapacite(40).Construire();

        classe.ModifierCapacite(Capacite.Depuis(45).Value, 40, Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        classe.Capacite.Valeur.ShouldBe(45);
        var evenement = classe.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CapaciteClasseModifiee>();
        evenement.AncienneCapacite.ShouldBe(40);
    }

    [Fact]
    public void Fermer_une_classe_qui_compte_des_eleves_echoue()
    {
        var classe = new ClasseBuilder().Construire();

        classe.Fermer(3, Temps.Au(2026, 10, 1)).Error.ShouldBe(ClasseErrors.ClasseNonVide);
    }

    [Fact]
    public void Fermer_une_classe_vide_leve_ClasseFermee()
    {
        var classe = new ClasseBuilder().Construire();

        classe.Fermer(0, Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        classe.EstOuverte.ShouldBeFalse();
        classe.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ClasseFermee>();
    }
}
