using BuildingBlocks.Domain;
using Rh.Domain.Contrats;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;
using Rh.Tests.Domain.Builders;

namespace Rh.Tests.Domain.Paie;

public sealed class PaieTests
{
    private static readonly MoisPaie Octobre = MoisPaie.Depuis(2026, 10).Value;
    private static readonly EmployeId Rodrigue = EmployeId.Nouveau();

    private static PeriodeDePaie Periode()
    {
        var periode = PeriodeDePaie.Ouvrir(Ecoles.LesEtoiles, Octobre, PlafondAvance.ParDefaut);
        periode.AjouterBulletin(Rodrigue, Money.FromXof(150_000)).IsSuccess.ShouldBeTrue();
        return periode;
    }

    [Fact]
    public void Le_net_ajoute_les_primes_et_retire_retenues_et_avances()
    {
        var periode = Periode();

        periode.AjouterPrime(Rodrigue, "Prime d'examen", Money.FromXof(20_000)).IsSuccess.ShouldBeTrue();
        periode.AjouterRetenue(Rodrigue, "Absence non justifiée", Money.FromXof(5_000)).IsSuccess.ShouldBeTrue();
        periode.AccorderAvance(Rodrigue, Money.FromXof(50_000), new DateOnly(2026, 10, 15)).IsSuccess.ShouldBeTrue();

        var bulletin = periode.Bulletins.Single();
        bulletin.Brut.ShouldBe(Money.FromXof(170_000));
        bulletin.Net.ShouldBe(Money.FromXof(115_000));
    }

    [Fact]
    public void Les_avances_du_mois_ne_depassent_pas_la_moitie_du_salaire_de_base()
    {
        var periode = Periode();
        periode.AccorderAvance(Rodrigue, Money.FromXof(50_000), new DateOnly(2026, 10, 10)).IsSuccess.ShouldBeTrue();

        periode.AccorderAvance(Rodrigue, Money.FromXof(25_001), new DateOnly(2026, 10, 20)).Error.ShouldBe(PaieErrors.PlafondAvanceDepasse);
    }

    [Fact]
    public void Un_employe_n_a_qu_un_bulletin_par_mois()
    {
        Periode().AjouterBulletin(Rodrigue, Money.FromXof(1)).Error.ShouldBe(PaieErrors.BulletinEnDouble);
    }

    [Fact]
    public void Valider_fige_la_paie_et_leve_PaieValidee_avec_la_masse_salariale()
    {
        var periode = Periode();
        periode.AjouterBulletin(EmployeId.Nouveau(), Money.FromXof(100_000)).IsSuccess.ShouldBeTrue();

        periode.Valider(Horloge.Au(2026, 10, 28)).IsSuccess.ShouldBeTrue();

        periode.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PaieValidee>().MasseSalariale.ShouldBe(Money.FromXof(250_000));
        periode.AjouterPrime(Rodrigue, "Oubli", Money.FromXof(1_000)).Error.ShouldBe(PaieErrors.PaieFigee);
    }

    [Fact]
    public void Une_paie_avec_un_net_negatif_ne_se_valide_pas()
    {
        var periode = Periode();
        periode.AjouterRetenue(Rodrigue, "Remboursement de prêt", Money.FromXof(160_000)).IsSuccess.ShouldBeTrue();

        periode.Valider(Horloge.Au(2026, 10, 28)).Error.ShouldBe(PaieErrors.NetNegatif);
    }

    [Fact]
    public void Marquer_payee_une_paie_non_validee_echoue()
    {
        Periode().MarquerPayee(Horloge.Au(2026, 10, 30)).Error.ShouldBe(PaieErrors.TransitionInterdite(StatutPaie.Brouillon, StatutPaie.Payee));
    }

    [Fact]
    public void Une_paie_validee_puis_payee_leve_PaiePayee()
    {
        var periode = Periode();
        periode.Valider(Horloge.Au(2026, 10, 28)).IsSuccess.ShouldBeTrue();

        periode.MarquerPayee(Horloge.Au(2026, 10, 30)).IsSuccess.ShouldBeTrue();

        periode.DomainEvents.OfType<PaiePayee>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Un_titulaire_arrive_le_16_est_paye_au_prorata()
    {
        var contrat = Contrat.Signer(
            EmployeBuilder.Enseignant(), TypeContrat.Titulaire, PeriodeContrat.Depuis(new DateOnly(2026, 10, 16), null).Value,
            SalaireMensuel.Depuis(Money.FromXof(155_000)).Value, null, false, Horloge.Au(2026, 10, 16)).Value;

        CalculateurPaie.SalaireDeBase(contrat, Octobre, null).Value.ShouldBe(Money.FromXof(80_000));
    }

    [Fact]
    public void Un_vacataire_est_paye_sur_ses_heures_validees()
    {
        var enseignant = EmployeBuilder.Enseignant();
        var contrat = Contrat.Signer(
            enseignant, TypeContrat.Vacataire, PeriodeContrat.Depuis(new DateOnly(2026, 9, 1), new DateOnly(2027, 7, 31)).Value,
            null, TauxHoraire.Depuis(Money.FromXof(3_000)).Value, false, Horloge.Au(2026, 9, 1)).Value;
        var feuille = FeuilleDHeures.Ouvrir(Ecoles.LesEtoiles, enseignant.Id, Octobre);
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 5), Guid.CreateVersion7(), HeuresEffectuees.Depuis(600).Value).IsSuccess.ShouldBeTrue();
        feuille.Soumettre().IsSuccess.ShouldBeTrue();

        CalculateurPaie.SalaireDeBase(contrat, Octobre, feuille).Error.ShouldBe(CalculateurPaie.FeuilleManquante);
        feuille.Valider(Horloge.Au(2026, 11, 2)).IsSuccess.ShouldBeTrue();
        CalculateurPaie.SalaireDeBase(contrat, Octobre, feuille).Value.ShouldBe(Money.FromXof(30_000));
    }
}
