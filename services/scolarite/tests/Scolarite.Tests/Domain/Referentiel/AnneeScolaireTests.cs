using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Referentiel;

public sealed class AnneeScolaireTests
{
    [Fact]
    public void Creer_une_annee_de_septembre_a_juillet_la_met_en_preparation()
    {
        var resultat = AnneeScolaire.Creer(Ecoles.LesEtoiles, new DateOnly(2026, 9, 14), new DateOnly(2027, 7, 9));

        resultat.IsSuccess.ShouldBeTrue();
        resultat.Value.Statut.ShouldBe(StatutAnnee.EnPreparation);
        resultat.Value.Libelle.Valeur.ShouldBe("2026-2027");
        resultat.Value.TenantId.ShouldBe(Ecoles.LesEtoiles.Value);
        resultat.Value.Periodes.ShouldBeEmpty();
    }

    [Fact]
    public void Creer_une_annee_qui_finit_avant_de_commencer_echoue()
    {
        AnneeScolaire.Creer(Ecoles.LesEtoiles, new DateOnly(2027, 7, 9), new DateOnly(2026, 9, 14)).Error.ShouldBe(AnneeScolaireErrors.PeriodeInvalide);
    }

    [Fact]
    public void Creer_une_annee_sur_une_seule_annee_civile_echoue()
    {
        AnneeScolaire.Creer(Ecoles.LesEtoiles, new DateOnly(2026, 1, 5), new DateOnly(2026, 12, 18)).Error
            .ShouldBe(AnneeScolaireErrors.AnneesCivilesNonConsecutives);
    }

    [Fact]
    public void Creer_une_annee_de_plus_de_366_jours_echoue()
    {
        AnneeScolaire.Creer(Ecoles.LesEtoiles, new DateOnly(2026, 1, 5), new DateOnly(2027, 7, 9)).Error.ShouldBe(AnneeScolaireErrors.DureeTropLongue);
    }

    [Fact]
    public void Decouper_en_trimestres_cree_trois_periodes_numerotees()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();

        annee.DecouperEnPeriodes(TypePeriode.Trimestre, AnneeScolaireBuilder.Trimestres).IsSuccess.ShouldBeTrue();

        annee.Periodes.Select(p => p.Libelle).ShouldBe(["Trimestre 1", "Trimestre 2", "Trimestre 3"]);
        annee.PeriodeAu(new DateOnly(2027, 2, 1))!.Numero.ShouldBe(2);
        annee.PeriodeAu(new DateOnly(2026, 12, 25)).ShouldBeNull();
    }

    [Fact]
    public void Decouper_en_semestres_cree_deux_periodes()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();
        PlagePeriode[] semestres = [new(new DateOnly(2026, 9, 14), new DateOnly(2027, 1, 29)), new(new DateOnly(2027, 2, 1), new DateOnly(2027, 7, 9))];

        annee.DecouperEnPeriodes(TypePeriode.Semestre, semestres).IsSuccess.ShouldBeTrue();

        annee.Periodes.Count.ShouldBe(2);
    }

    [Fact]
    public void Decouper_en_trimestres_avec_deux_plages_echoue()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();

        annee.DecouperEnPeriodes(TypePeriode.Trimestre, AnneeScolaireBuilder.Trimestres[..2]).Error.ShouldBe(AnneeScolaireErrors.NombreDePeriodesInvalide);
    }

    [Fact]
    public void Decouper_avec_une_periode_hors_de_l_annee_echoue()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();
        PlagePeriode[] plages = [AnneeScolaireBuilder.Trimestres[0], AnneeScolaireBuilder.Trimestres[1], new(new DateOnly(2027, 4, 12), new DateOnly(2027, 7, 31))];

        annee.DecouperEnPeriodes(TypePeriode.Trimestre, plages).Error.ShouldBe(AnneeScolaireErrors.PeriodeHorsAnnee);
    }

    [Fact]
    public void Decouper_avec_des_periodes_qui_se_chevauchent_echoue()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();
        PlagePeriode[] plages = [AnneeScolaireBuilder.Trimestres[0], new(new DateOnly(2026, 12, 15), new DateOnly(2027, 3, 26)), AnneeScolaireBuilder.Trimestres[2]];

        annee.DecouperEnPeriodes(TypePeriode.Trimestre, plages).Error.ShouldBe(AnneeScolaireErrors.PeriodesChevauchantes);
    }

    [Fact]
    public void Decouper_une_annee_deja_ouverte_echoue()
    {
        var annee = new AnneeScolaireBuilder().Ouverte().Construire();

        annee.DecouperEnPeriodes(TypePeriode.Trimestre, AnneeScolaireBuilder.Trimestres).Error.ShouldBe(AnneeScolaireErrors.PeriodesFigees);
    }

    [Fact]
    public void Ouvrir_une_annee_decoupee_l_ouvre_et_leve_AnneeScolaireOuverte()
    {
        var annee = new AnneeScolaireBuilder().Construire();
        var temps = Temps.Au(2026, 9, 1);

        annee.Ouvrir(temps).IsSuccess.ShouldBeTrue();

        annee.Statut.ShouldBe(StatutAnnee.Ouverte);
        annee.OuverteLe.ShouldBe(temps.GetUtcNow());
        var evenement = annee.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AnneeScolaireOuverte>();
        evenement.AnneeScolaireId.ShouldBe(annee.Id);
        evenement.Libelle.ShouldBe("2026-2027");
    }

    [Fact]
    public void Ouvrir_une_annee_sans_periodes_echoue()
    {
        var annee = new AnneeScolaireBuilder().SansPeriodes().Construire();

        annee.Ouvrir(Temps.Au(2026, 9, 1)).Error.ShouldBe(AnneeScolaireErrors.PeriodesNonDefinies);
    }

    [Fact]
    public void Ouvrir_une_annee_deja_ouverte_echoue()
    {
        var annee = new AnneeScolaireBuilder().Ouverte().Construire();

        annee.Ouvrir(Temps.Au(2026, 9, 2)).Error.ShouldBe(AnneeScolaireErrors.TransitionInterdite(StatutAnnee.Ouverte, StatutAnnee.Ouverte));
    }

    [Fact]
    public void Cloturer_avant_la_date_de_fin_echoue()
    {
        var annee = new AnneeScolaireBuilder().Ouverte().Construire();

        annee.Cloturer(Temps.Au(2027, 7, 8)).Error.ShouldBe(AnneeScolaireErrors.ClotureAvantLaFin);
    }

    [Fact]
    public void Cloturer_apres_la_fin_leve_AnneeScolaireCloturee()
    {
        var annee = new AnneeScolaireBuilder().Ouverte().Construire();

        annee.Cloturer(Temps.Au(2027, 7, 9)).IsSuccess.ShouldBeTrue();

        annee.Statut.ShouldBe(StatutAnnee.Cloturee);
        annee.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AnneeScolaireCloturee>();
    }

    [Fact]
    public void Cloturer_une_annee_en_preparation_echoue()
    {
        var annee = new AnneeScolaireBuilder().Construire();

        annee.Cloturer(Temps.Au(2027, 8, 1)).Error.ShouldBe(AnneeScolaireErrors.TransitionInterdite(StatutAnnee.EnPreparation, StatutAnnee.Cloturee));
    }
}
