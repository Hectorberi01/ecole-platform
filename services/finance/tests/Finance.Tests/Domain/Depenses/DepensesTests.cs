using BuildingBlocks.Domain;
using Finance.Domain.Depenses;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Depenses;

public sealed class DepensesTests
{
    private static Depense Depense(long montant, CategorieDepense categorie = CategorieDepense.Energie) =>
        Finance.Domain.Depenses.Depense.Enregistrer(Ecoles.LesEtoiles, categorie, "Facture SBEE", Money.FromXof(montant), new DateOnly(2026, 10, 1), null, null, Temps.Au(2026, 10, 2)).Value;

    [Fact]
    public void Enregistrer_une_depense_leve_DepenseEnregistree()
    {
        Depense(45_000).DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<DepenseEnregistree>().Montant.ShouldBe(Money.FromXof(45_000));
    }

    [Fact]
    public void Une_depense_datee_dans_le_futur_est_refusee()
    {
        Finance.Domain.Depenses.Depense.Enregistrer(Ecoles.LesEtoiles, CategorieDepense.Energie, "SBEE", Money.FromXof(1), new DateOnly(2026, 10, 3), null, null, Temps.Au(2026, 10, 2)).Error
            .ShouldBe(DepensesErrors.DateFuture);
    }

    [Fact]
    public void Depasser_le_plafond_leve_BudgetDepasse_une_seule_fois()
    {
        var budget = Budget.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7());
        budget.FixerPlafond(CategorieDepense.Energie, Money.FromXof(100_000)).IsSuccess.ShouldBeTrue();

        budget.Compter(Depense(80_000), Temps.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();
        budget.Compter(Depense(30_000), Temps.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();
        budget.Compter(Depense(5_000), Temps.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();

        budget.Consomme[CategorieDepense.Energie].ShouldBe(Money.FromXof(115_000));
        budget.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<BudgetDepasse>().Consomme.ShouldBe(Money.FromXof(110_000));
    }

    [Fact]
    public void Une_depense_n_est_comptee_qu_une_fois()
    {
        var budget = Budget.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7());
        budget.FixerPlafond(CategorieDepense.Energie, Money.FromXof(100_000)).IsSuccess.ShouldBeTrue();
        var depense = Depense(10_000);
        budget.Compter(depense, Temps.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();

        budget.Compter(depense, Temps.Au(2026, 10, 2)).Error.ShouldBe(DepensesErrors.DejaComptee);
    }

    [Fact]
    public void Une_categorie_sans_plafond_n_est_pas_suivie()
    {
        Budget.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7()).Compter(Depense(10_000), Temps.Au(2026, 10, 2)).Error.ShouldBe(DepensesErrors.CategorieSansPlafond);
    }
}
