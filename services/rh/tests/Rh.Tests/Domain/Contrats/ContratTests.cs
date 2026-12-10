using BuildingBlocks.Domain;
using Rh.Domain.Contrats;
using Rh.Tests.Domain.Builders;

namespace Rh.Tests.Domain.Contrats;

public sealed class ContratTests
{
    private static readonly SalaireMensuel Salaire = SalaireMensuel.Depuis(Money.FromXof(150_000)).Value;
    private static readonly TauxHoraire Taux = TauxHoraire.Depuis(Money.FromXof(2_500)).Value;
    private static readonly PeriodeContrat DepuisSeptembre = PeriodeContrat.Depuis(new DateOnly(2026, 9, 1), null).Value;

    [Fact]
    public void Signer_un_contrat_de_titulaire_leve_ContratSigne_sans_montant()
    {
        var contrat = Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Titulaire, DepuisSeptembre, Salaire, null, false, Horloge.Au(2026, 9, 1)).Value;

        contrat.Statut.ShouldBe(StatutContrat.EnCours);
        contrat.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ContratSigne>().Fin.ShouldBeNull();
    }

    [Fact]
    public void Un_vacataire_a_un_taux_horaire_et_pas_de_salaire()
    {
        Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Vacataire, DepuisSeptembre, Salaire, null, false, Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(ContratsErrors.RemunerationIncoherente);
        Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Vacataire, DepuisSeptembre, null, Taux, false, Horloge.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Un_CDD_a_une_date_de_fin()
    {
        Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Cdd, DepuisSeptembre, Salaire, null, false, Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(ContratsErrors.FinObligatoire);
    }

    [Fact]
    public void Un_deuxieme_contrat_en_cours_est_refuse()
    {
        Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Titulaire, DepuisSeptembre, Salaire, null, true, Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(ContratsErrors.ContratDejaEnCours);
    }

    [Fact]
    public void Une_periode_qui_finit_avant_de_commencer_est_refusee()
    {
        PeriodeContrat.Depuis(new DateOnly(2026, 9, 1), new DateOnly(2026, 8, 31)).Error.ShouldBe(ContratsErrors.PeriodeInvalide);
    }

    [Fact]
    public void Terminer_un_contrat_fixe_sa_fin_et_leve_ContratTermine()
    {
        var contrat = Contrat.Signer(EmployeBuilder.Enseignant(), TypeContrat.Titulaire, DepuisSeptembre, Salaire, null, false, Horloge.Au(2026, 9, 1)).Value;
        contrat.ClearDomainEvents();

        contrat.Terminer(new DateOnly(2027, 7, 31), Horloge.Au(2027, 7, 31)).IsSuccess.ShouldBeTrue();

        contrat.Periode.Fin.ShouldBe(new DateOnly(2027, 7, 31));
        contrat.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ContratTermine>();
        contrat.Terminer(new DateOnly(2027, 8, 1), Horloge.Au(2027, 8, 1)).Error.ShouldBe(ContratsErrors.DejaTermine);
    }

    [Fact]
    public void Le_taux_horaire_arrondit_au_franc_inferieur()
    {
        Taux.Pour(50).ShouldBe(Money.FromXof(2_083));
    }
}
