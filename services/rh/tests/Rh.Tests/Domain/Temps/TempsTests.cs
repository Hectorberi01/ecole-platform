using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;
using Rh.Tests.Domain.Builders;

namespace Rh.Tests.Domain.Temps;

public sealed class TempsTests
{
    private static readonly MoisPaie Octobre = MoisPaie.Depuis(2026, 10).Value;
    private static readonly HeuresEffectuees DeuxHeures = HeuresEffectuees.Depuis(120).Value;

    private static FeuilleDHeures Feuille() => FeuilleDHeures.Ouvrir(Ecoles.LesEtoiles, EmployeId.Nouveau(), Octobre);

    [Fact]
    public void Valider_une_feuille_soumise_leve_FeuilleDHeuresValidee_avec_le_total()
    {
        var feuille = Feuille();
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 5), Guid.CreateVersion7(), DeuxHeures).IsSuccess.ShouldBeTrue();
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 6), Guid.CreateVersion7(), HeuresEffectuees.Depuis(55).Value).IsSuccess.ShouldBeTrue();

        feuille.Soumettre().IsSuccess.ShouldBeTrue();
        feuille.Valider(Horloge.Au(2026, 11, 2)).IsSuccess.ShouldBeTrue();

        feuille.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<FeuilleDHeuresValidee>().Minutes.ShouldBe(175);
    }

    [Fact]
    public void Une_seance_n_est_comptee_qu_une_fois()
    {
        var feuille = Feuille();
        var seance = Guid.CreateVersion7();
        feuille.AjouterSeance(seance, new DateOnly(2026, 10, 5), Guid.CreateVersion7(), DeuxHeures).IsSuccess.ShouldBeTrue();

        feuille.AjouterSeance(seance, new DateOnly(2026, 10, 5), Guid.CreateVersion7(), DeuxHeures).Error.ShouldBe(TempsErrors.SeanceDejaComptee);
    }

    [Fact]
    public void Une_seance_d_un_autre_mois_est_refusee()
    {
        Feuille().AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 11, 2), Guid.CreateVersion7(), DeuxHeures).Error.ShouldBe(TempsErrors.HorsDuMois);
    }

    [Fact]
    public void Une_feuille_vide_ne_se_soumet_pas()
    {
        Feuille().Soumettre().Error.ShouldBe(TempsErrors.FeuilleVide);
    }

    [Fact]
    public void Une_feuille_rejetee_redevient_modifiable()
    {
        var feuille = Feuille();
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 5), Guid.CreateVersion7(), DeuxHeures).IsSuccess.ShouldBeTrue();
        feuille.Soumettre().IsSuccess.ShouldBeTrue();

        feuille.Rejeter("Séance du 5 en double").IsSuccess.ShouldBeTrue();

        feuille.Statut.ShouldBe(StatutFeuille.Brouillon);
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 7), Guid.CreateVersion7(), DeuxHeures).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Valider_une_feuille_non_soumise_echoue()
    {
        Feuille().Valider(Horloge.Au(2026, 11, 2)).Error.ShouldBe(TempsErrors.FeuilleTransitionInterdite(StatutFeuille.Brouillon, StatutFeuille.Validee));
    }

    [Fact]
    public void Accorder_un_conge_leve_CongeAccorde()
    {
        var conge = Conge.Demander(Ecoles.LesEtoiles, EmployeId.Nouveau(), TypeConge.Annuel, new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 2)).Value;

        conge.Accorder([], Horloge.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();

        conge.NombreDeJours.ShouldBe(13);
        conge.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CongeAccorde>();
    }

    [Fact]
    public void Deux_conges_accordes_ne_se_chevauchent_pas()
    {
        var employe = EmployeId.Nouveau();
        var noel = Conge.Demander(Ecoles.LesEtoiles, employe, TypeConge.Annuel, new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 2)).Value;
        noel.Accorder([], Horloge.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();
        var autre = Conge.Demander(Ecoles.LesEtoiles, employe, TypeConge.Exceptionnel, new DateOnly(2027, 1, 2), new DateOnly(2027, 1, 3)).Value;

        autre.Accorder([noel], Horloge.Au(2026, 12, 1)).Error.ShouldBe(TempsErrors.Chevauchement);
    }

    [Fact]
    public void Un_conge_commence_ne_s_annule_plus()
    {
        var conge = Conge.Demander(Ecoles.LesEtoiles, EmployeId.Nouveau(), TypeConge.Annuel, new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 2)).Value;
        conge.Accorder([], Horloge.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();

        conge.Annuler(Horloge.Au(2026, 12, 22)).Error.ShouldBe(TempsErrors.CongeTransitionInterdite(StatutConge.Accorde, StatutConge.Annule));
        conge.Annuler(Horloge.Au(2026, 12, 20)).IsSuccess.ShouldBeTrue();
    }
}
